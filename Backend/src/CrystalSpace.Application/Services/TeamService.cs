using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces;
using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Application.Interfaces.Services;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Application.Services;

/// <summary>
/// Teams are organisational units of type <c>Team</c> that always belong to a department.
/// Membership lives in <see cref="EmployeeAssignment"/> (role, primary flag, start/end) so
/// history survives people leaving; <c>Employee.TeamId</c> stays the canonical primary team.
/// </summary>
public sealed class TeamService(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock,
    IDepartmentService departments) : ITeamService
{
    // ------------------------------------------------------------ reads

    public async Task<PagedResult<TeamListItemDto>> GetPagedAsync(
        TeamQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var visible = (await departments.GetPagedAsync(
            new DepartmentQuery { Page = 1, PageSize = 200 }, ct)).Items.Select(item => item.Id).ToList();

        var teams = unitOfWork.Organization.OrganizationalUnits.Query()
            .Where(unit => unit.TenantId == tenantId && unit.Type == OrganizationalUnit.TeamType &&
                           unit.DepartmentId != null && visible.Contains(unit.DepartmentId!.Value));

        if (query.DepartmentId is { } departmentId)
        {
            if (!visible.Contains(departmentId))
                throw new ForbiddenException("You do not have access to this department");

            teams = teams.Where(unit => unit.DepartmentId == departmentId);
        }

        if (query.ArchivedOnly == true)
            teams = teams.Where(unit => unit.Status == TeamStatus.Archived);
        else if (!query.IncludeArchived)
            teams = teams.Where(unit => unit.Status != TeamStatus.Archived);

        if (query.Status is { } status)
            teams = teams.Where(unit => unit.Status == status);

        if (query.LeaderEmployeeId is { } leaderId)
            teams = teams.Where(unit => unit.HeadEmployeeId == leaderId);

        if (query.WithoutLeader == true)
            teams = teams.Where(unit => unit.HeadEmployeeId == null);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            teams = teams.Where(unit =>
                unit.Name.ToLower().Contains(term) ||
                unit.Code.ToLower().Contains(term) ||
                (unit.Description != null && unit.Description.ToLower().Contains(term)));
        }

        var total = await teams.CountAsync(ct);
        var paged = await Sort(teams, query)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return new PagedResult<TeamListItemDto>(
            await ToListItemsAsync(tenantId, paged, ct), query.Page, query.PageSize, total);
    }

    public async Task<TeamDetailDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var team = await FindAsync(tenantId, id, tracked: false, ct);
        await EnsureInScopeAsync(team, ct);

        var members = await GetMembersAsync(id, includeFormer: true, ct);
        var department = team.DepartmentId is { } departmentId
            ? await unitOfWork.Organization.Departments.Query()
                .Where(item => item.TenantId == tenantId && item.Id == departmentId)
                .Select(item => new { item.Name, item.ManagerEmployeeId })
                .FirstOrDefaultAsync(ct)
            : null;

        var names = await EmployeeNamesAsync(tenantId,
            [team.HeadEmployeeId, team.AssistantHeadEmployeeId, department?.ManagerEmployeeId], ct);

        return new TeamDetailDto(
            team.Id, team.Name, team.Code, team.Description,
            team.DepartmentId, department?.Name, department?.ManagerEmployeeId,
            department?.ManagerEmployeeId is { } headId ? names.GetValueOrDefault(headId) : null,
            team.HeadEmployeeId,
            team.HeadEmployeeId is { } leaderId ? names.GetValueOrDefault(leaderId) : null,
            team.AssistantHeadEmployeeId,
            team.AssistantHeadEmployeeId is { } assistantId ? names.GetValueOrDefault(assistantId) : null,
            team.Status.ToString(), team.Category, team.Location, team.WorkMode,
            members.Count(member => member.IsActive), members.Count(member => !member.IsActive),
            team.Status == TeamStatus.Archived, team.ArchivedAt, team.ArchiveReason,
            team.CreatedAt, team.UpdatedAt, members);
    }

    // ------------------------------------------------------------ commands

    public async Task<TeamDetailDto> CreateAsync(
        CreateTeamRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var name = RequireName(request.Name);
        var department = await ResolveDepartmentAsync(tenantId, request.DepartmentId, ct);
        var status = request.Status ?? TeamStatus.Active;

        if (status == TeamStatus.Archived)
            throw Invalid("status", "Create the team first, then archive it");

        var code = string.IsNullOrWhiteSpace(request.Code)
            ? await NextCodeAsync(tenantId, ct)
            : request.Code.Trim().ToUpperInvariant();

        await EnsureCodeIsFreeAsync(tenantId, code, null, ct);
        await EnsureLeadersAreActiveAsync(tenantId,
            [request.LeaderEmployeeId, request.AssistantLeaderEmployeeId], ct);

        var team = new OrganizationalUnit
        {
            TenantId = tenantId,
            Name = name,
            Code = code,
            Type = OrganizationalUnit.TeamType,
            DepartmentId = department.Id,
            HeadEmployeeId = request.LeaderEmployeeId,
            AssistantHeadEmployeeId = request.AssistantLeaderEmployeeId,
            Description = Clean(request.Description),
            Category = Clean(request.Category),
            Location = Clean(request.Location),
            WorkMode = Clean(request.WorkMode),
            Status = status
        };

        await unitOfWork.Organization.OrganizationalUnits.AddAsync(team, ct);
        await LogAsync(department.Id, "TeamCreated", team.Id,
            $"Team {team.Name} created in {department.Name}", null, team.Name, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return await GetAsync(team.Id, ct);
    }

    public async Task<TeamDetailDto> UpdateAsync(
        Guid id, UpdateTeamRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var team = await FindAsync(tenantId, id, tracked: true, ct);
        await EnsureInScopeAsync(team, ct);

        var department = await ResolveDepartmentAsync(tenantId, request.DepartmentId ?? team.DepartmentId, ct);
        var previousDepartmentId = team.DepartmentId;

        var code = string.IsNullOrWhiteSpace(request.Code)
            ? team.Code
            : request.Code.Trim().ToUpperInvariant();

        await EnsureCodeIsFreeAsync(tenantId, code, team.Id, ct);
        await EnsureLeadersAreActiveAsync(tenantId,
            [request.LeaderEmployeeId, request.AssistantLeaderEmployeeId], ct);

        var status = request.Status ?? team.Status;

        if (status == TeamStatus.Archived)
            status = team.Status;

        team.Name = RequireName(request.Name);
        team.Code = code;
        team.DepartmentId = department.Id;
        team.HeadEmployeeId = request.LeaderEmployeeId;
        team.AssistantHeadEmployeeId = request.AssistantLeaderEmployeeId;
        team.Description = Clean(request.Description);
        team.Category = Clean(request.Category);
        team.Location = Clean(request.Location);
        team.WorkMode = Clean(request.WorkMode);
        team.Status = status;
        team.UpdatedAt = clock.UtcNow;

        await LogAsync(department.Id, "TeamUpdated", team.Id,
            $"Team {team.Name} updated", null, null, ct);

        if (previousDepartmentId != department.Id)
            await LogAsync(department.Id, "TeamTransferred", team.Id,
                $"Team {team.Name} moved into {department.Name}", null, department.Name, ct);

        await unitOfWork.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    public async Task<TeamDetailDto> ChangeStatusAsync(
        Guid id, ChangeTeamStatusRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var team = await FindAsync(tenantId, id, tracked: true, ct);
        await EnsureInScopeAsync(team, ct);

        if (request.Status == TeamStatus.Archived)
            throw Invalid("status", "Use the archive action to archive a team");

        var previous = team.Status;
        team.Status = request.Status;
        team.UpdatedAt = clock.UtcNow;

        await LogAsync(team.DepartmentId, "TeamStatusChanged", team.Id,
            $"Team {team.Name} status changed from {previous} to {request.Status}" +
            (string.IsNullOrWhiteSpace(request.Reason) ? string.Empty : $" ({request.Reason})"),
            previous.ToString(), request.Status.ToString(), ct);

        await unitOfWork.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    public async Task<TeamDetailDto> ArchiveAsync(
        Guid id, ArchiveTeamRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var team = await FindAsync(tenantId, id, tracked: true, ct);
        await EnsureInScopeAsync(team, ct);

        if (team.Status == TeamStatus.Archived)
            throw new BusinessRuleException("This team is already archived");

        var activeMembers = await unitOfWork.Organization.Assignments.Query()
            .CountAsync(assignment => assignment.TenantId == tenantId &&
                                      assignment.OrganizationalUnitId == id &&
                                      assignment.EndDate == null, ct);

        if (activeMembers > 0)
            throw new BusinessRuleException(
                "Move the active members to another team before archiving this team");

        team.Status = TeamStatus.Archived;
        team.IsArchived = true;
        team.ArchivedAt = clock.UtcNow;
        team.ArchiveReason = Clean(request.Reason);
        team.UpdatedAt = clock.UtcNow;

        await LogAsync(team.DepartmentId, "TeamArchived", team.Id,
            $"Team {team.Name} archived", null, Clean(request.Reason), ct);

        await unitOfWork.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    public async Task<TeamDetailDto> RestoreAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var team = await FindAsync(tenantId, id, tracked: true, ct);
        await EnsureInScopeAsync(team, ct);

        team.Status = TeamStatus.Active;
        team.IsArchived = false;
        team.ArchivedAt = null;
        team.ArchiveReason = null;
        team.UpdatedAt = clock.UtcNow;

        await LogAsync(team.DepartmentId, "TeamRestored", team.Id,
            $"Team {team.Name} restored", null, null, ct);

        await unitOfWork.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    public async Task<TeamDetailDto> AssignLeadershipAsync(
        Guid id, AssignTeamLeadershipRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var team = await FindAsync(tenantId, id, tracked: true, ct);
        await EnsureInScopeAsync(team, ct);

        await EnsureLeadersAreActiveAsync(tenantId,
            [request.LeaderEmployeeId, request.AssistantLeaderEmployeeId], ct);

        var previousLeaderId = team.HeadEmployeeId;
        team.HeadEmployeeId = request.LeaderEmployeeId;
        team.AssistantHeadEmployeeId = request.AssistantLeaderEmployeeId;
        team.UpdatedAt = clock.UtcNow;

        if (previousLeaderId != request.LeaderEmployeeId)
        {
            var names = await EmployeeNamesAsync(tenantId,
                [previousLeaderId, request.LeaderEmployeeId], ct);

            await LogAsync(team.DepartmentId, "TeamLeaderChanged", team.Id,
                $"Team leader of {team.Name} changed from " +
                $"{(previousLeaderId is { } oldId ? names.GetValueOrDefault(oldId) : null) ?? "unassigned"} to " +
                $"{(request.LeaderEmployeeId is { } newId ? names.GetValueOrDefault(newId) : null) ?? "unassigned"}",
                previousLeaderId?.ToString(), request.LeaderEmployeeId?.ToString(), ct);
        }

        await unitOfWork.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    // ------------------------------------------------------------ membership

    public async Task<IReadOnlyList<TeamMemberDto>> GetMembersAsync(
        Guid id, bool includeFormer, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var assignments = await unitOfWork.Organization.Assignments.Query()
            .Where(assignment => assignment.TenantId == tenantId && assignment.OrganizationalUnitId == id &&
                                 (includeFormer || assignment.EndDate == null))
            .OrderBy(assignment => assignment.EndDate != null)
            .ThenByDescending(assignment => assignment.StartDate)
            .ToListAsync(ct);

        if (assignments.Count == 0)
            return [];

        var employeeIds = assignments.Select(assignment => assignment.EmployeeId).Distinct().ToList();

        var employees = await unitOfWork.Organization.Query()
            .Where(employee => employee.TenantId == tenantId && employeeIds.Contains(employee.Id))
            .Select(employee => new
            {
                employee.Id,
                employee.EmployeeCode,
                employee.FirstName,
                employee.LastName,
                employee.Status,
                Designation = employee.Designation != null ? employee.Designation.Title : null
            })
            .ToListAsync(ct);

        var byId = employees.ToDictionary(employee => employee.Id);

        return assignments.Select(assignment =>
        {
            var employee = byId.GetValueOrDefault(assignment.EmployeeId);

            return new TeamMemberDto(
                assignment.Id,
                assignment.EmployeeId,
                employee is null ? "Unknown employee" : $"{employee.FirstName} {employee.LastName}".Trim(),
                employee?.EmployeeCode ?? string.Empty,
                employee?.Designation,
                assignment.Role,
                assignment.IsPrimary,
                employee?.Status.ToString() ?? "Unknown",
                assignment.StartDate,
                assignment.EndDate,
                assignment.EndDate == null);
        }).ToList();
    }

    public async Task<TeamMemberResultDto> AddMembersAsync(
        Guid id, AddTeamMembersRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var team = await FindAsync(tenantId, id, tracked: true, ct);
        await EnsureInScopeAsync(team, ct);

        if (team.Status == TeamStatus.Archived)
            throw new BusinessRuleException("Restore the team before adding members");

        if (request.EmployeeIds.Count == 0)
            throw Invalid("employeeIds", "Select at least one employee");

        var ids = request.EmployeeIds.Distinct().ToList();

        var employees = await unitOfWork.Organization.Query(false)
            .Where(employee => employee.TenantId == tenantId && ids.Contains(employee.Id))
            .ToListAsync(ct);

        var activeAssignments = await unitOfWork.Organization.Assignments.Query()
            .Where(assignment => assignment.TenantId == tenantId &&
                                 assignment.OrganizationalUnitId == id &&
                                 assignment.EndDate == null)
            .ToListAsync(ct);

        var existing = activeAssignments.Select(assignment => assignment.EmployeeId).ToHashSet();
        var role = string.IsNullOrWhiteSpace(request.Role) ? "Member" : request.Role.Trim();
        var startDate = request.StartDate is { } date
            ? date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)
            : clock.UtcNow;

        var added = 0;
        var messages = new List<string>();

        foreach (var employeeId in ids)
        {
            var employee = employees.FirstOrDefault(item => item.Id == employeeId);

            if (employee is null)
            {
                messages.Add("One or more employees were not found");
                continue;
            }

            if (existing.Contains(employeeId))
            {
                messages.Add($"{employee.FirstName} {employee.LastName} is already a member");
                continue;
            }

            // Teams live inside one department, so members must belong to it.
            if (team.DepartmentId is { } teamDepartmentId && employee.DepartmentId != teamDepartmentId)
            {
                messages.Add(
                    $"{employee.FirstName} {employee.LastName} belongs to another department");
                continue;
            }

            if (request.IsPrimary == true)
            {
                var primaries = await unitOfWork.Organization.Assignments.Query(false)
                    .Where(assignment => assignment.TenantId == tenantId &&
                                         assignment.EmployeeId == employeeId &&
                                         assignment.EndDate == null && assignment.IsPrimary)
                    .ToListAsync(ct);

                foreach (var primary in primaries)
                {
                    primary.EndDate = clock.UtcNow;
                    primary.IsPrimary = false;
                }
            }

            await unitOfWork.Organization.Assignments.AddAsync(new EmployeeAssignment
            {
                TenantId = tenantId,
                EmployeeId = employeeId,
                OrganizationalUnitId = team.Id,
                Role = role,
                IsPrimary = request.IsPrimary == true,
                StartDate = startDate
            }, ct);

            // Keep the canonical pointer on the employee in step with the membership model.
            if (request.IsPrimary == true || employee.TeamId == null)
            {
                employee.TeamId = team.Id;
                employee.UpdatedAt = clock.UtcNow;
            }

            await unitOfWork.Organization.History.AddAsync(new EmployeeHistory
            {
                TenantId = tenantId,
                EmployeeId = employeeId,
                Action = "TeamMembershipAdded",
                Entity = "Team",
                EntityId = team.Id,
                Details = $"Added to team {team.Name} as {role}",
                PerformedBy = currentUser.Email ?? "system",
                PerformedByUserId = currentUser.UserId,
                OccurredAt = clock.UtcNow
            }, ct);

            added++;
            existing.Add(employeeId);
        }

        if (added > 0)
        {
            await LogAsync(team.DepartmentId, "TeamMembersAdded", team.Id,
                $"{added} employee{(added == 1 ? string.Empty : "s")} added to {team.Name}", null, null, ct);
            await unitOfWork.SaveChangesAsync(ct);
        }

        return new TeamMemberResultDto(added, ids.Count - added, messages);
    }

    public async Task<TeamMemberResultDto> RemoveMemberAsync(
        Guid id, Guid employeeId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var team = await FindAsync(tenantId, id, tracked: true, ct);
        await EnsureInScopeAsync(team, ct);

        var assignments = await unitOfWork.Organization.Assignments.Query(false)
            .Where(assignment => assignment.TenantId == tenantId &&
                                 assignment.OrganizationalUnitId == id &&
                                 assignment.EmployeeId == employeeId &&
                                 assignment.EndDate == null)
            .ToListAsync(ct);

        if (assignments.Count == 0)
            throw new BusinessRuleException("This employee is not an active member of the team");

        var employee = await unitOfWork.Organization.Query(false)
            .FirstOrDefaultAsync(item => item.TenantId == tenantId && item.Id == employeeId, ct);

        foreach (var assignment in assignments)
        {
            assignment.EndDate = clock.UtcNow;
            assignment.IsPrimary = false;
        }

        if (employee is not null && employee.TeamId == id)
        {
            var nextPrimary = await unitOfWork.Organization.Assignments.Query()
                .Where(assignment => assignment.TenantId == tenantId &&
                                     assignment.EmployeeId == employeeId &&
                                     assignment.EndDate == null && assignment.IsPrimary)
                .Select(assignment => assignment.OrganizationalUnitId)
                .FirstOrDefaultAsync(ct);

            employee.TeamId = nextPrimary == Guid.Empty ? null : nextPrimary;
            employee.UpdatedAt = clock.UtcNow;
        }

        await unitOfWork.Organization.History.AddAsync(new EmployeeHistory
        {
            TenantId = tenantId,
            EmployeeId = employeeId,
            Action = "TeamMembershipRemoved",
            Entity = "Team",
            EntityId = team.Id,
            Details = $"Removed from team {team.Name}",
            PerformedBy = currentUser.Email ?? "system",
            PerformedByUserId = currentUser.UserId,
            OccurredAt = clock.UtcNow
        }, ct);

        await LogAsync(team.DepartmentId, "TeamMemberRemoved", team.Id,
            $"An employee was removed from {team.Name}", null, null, ct);

        await unitOfWork.SaveChangesAsync(ct);
        return new TeamMemberResultDto(0, 0, [$"Member removed from {team.Name}"]);
    }

    // ------------------------------------------------------------ helpers

    private async Task<Department> ResolveDepartmentAsync(
        Guid tenantId, Guid? departmentId, CancellationToken ct)
    {
        if (departmentId is not { } id)
            throw Invalid("departmentId", "A team must belong to a department");

        var department = await unitOfWork.Organization.Departments.Query()
            .FirstOrDefaultAsync(item => item.TenantId == tenantId && item.Id == id, ct)
            ?? throw Invalid("departmentId", "Department was not found in this workspace");

        if (department.Status == DepartmentStatus.Archived)
            throw new BusinessRuleException("A team cannot be placed in an archived department");

        var visible = (await departments.GetPagedAsync(
            new DepartmentQuery { Page = 1, PageSize = 200 }, ct)).Items.Select(item => item.Id);

        if (!visible.Contains(department.Id))
            throw new ForbiddenException("You do not have access to this department");

        return department;
    }

    private async Task EnsureInScopeAsync(OrganizationalUnit team, CancellationToken ct)
    {
        if (team.DepartmentId is not { } departmentId)
            return;

        await ResolveDepartmentAsync(currentUser.RequireTenantId(), departmentId, ct);
    }

    private async Task<OrganizationalUnit> FindAsync(
        Guid tenantId, Guid id, bool tracked, CancellationToken ct) =>
        await unitOfWork.Organization.OrganizationalUnits.Query(!tracked)
            .FirstOrDefaultAsync(unit => unit.TenantId == tenantId && unit.Id == id &&
                                         unit.Type == OrganizationalUnit.TeamType, ct)
        ?? throw new NotFoundException("Team not found");

    private async Task EnsureCodeIsFreeAsync(
        Guid tenantId, string code, Guid? excludeId, CancellationToken ct)
    {
        var taken = await unitOfWork.Organization.OrganizationalUnits.Query().AnyAsync(
            unit => unit.TenantId == tenantId && unit.Code.ToLower() == code.ToLower() &&
                    (excludeId == null || unit.Id != excludeId), ct);

        if (taken)
            throw new ConflictException($"A unit with code '{code}' already exists");
    }

    private async Task<string> NextCodeAsync(Guid tenantId, CancellationToken ct)
    {
        var codes = await unitOfWork.Organization.OrganizationalUnits.Query()
            .Where(unit => unit.TenantId == tenantId && unit.Code.StartsWith("TEAM-"))
            .Select(unit => unit.Code)
            .ToListAsync(ct);

        var numbers = codes
            .Select(code => int.TryParse(code.AsSpan(5), out var value) ? value : 0)
            .DefaultIfEmpty(0)
            .Max();

        return $"TEAM-{numbers + 1:D3}";
    }

    private async Task EnsureLeadersAreActiveAsync(
        Guid tenantId, IEnumerable<Guid?> employeeIds, CancellationToken ct)
    {
        var ids = employeeIds.Where(id => id.HasValue).Select(id => id!.Value).Distinct().ToList();
        if (ids.Count == 0)
            return;

        var employees = await unitOfWork.Organization.Query()
            .Where(employee => employee.TenantId == tenantId && ids.Contains(employee.Id))
            .Select(employee => new { employee.Id, employee.Status, employee.ArchivedAt })
            .ToListAsync(ct);

        if (employees.Count != ids.Count)
            throw Invalid("leaderEmployeeId", "One or more selected employees were not found");

        if (employees.Any(employee => employee.ArchivedAt != null ||
                                      employee.Status is EmployeeStatus.Exited or EmployeeStatus.Terminated))
            throw Invalid("leaderEmployeeId", "A team leader must be an active employee");
    }

    private async Task<List<TeamListItemDto>> ToListItemsAsync(
        Guid tenantId, IReadOnlyList<OrganizationalUnit> teams, CancellationToken ct)
    {
        if (teams.Count == 0)
            return [];

        var teamIds = teams.Select(team => team.Id).ToList();

        var memberCounts = await unitOfWork.Organization.Assignments.Query()
            .Where(assignment => assignment.TenantId == tenantId &&
                                 teamIds.Contains(assignment.OrganizationalUnitId) &&
                                 assignment.EndDate == null)
            .GroupBy(assignment => assignment.OrganizationalUnitId)
            .Select(group => new { TeamId = group.Key, Count = group.Count() })
            .ToDictionaryAsync(item => item.TeamId, item => item.Count, ct);

        var departmentIds = teams.Where(team => team.DepartmentId.HasValue)
            .Select(team => team.DepartmentId!.Value).Distinct().ToList();

        var departmentNames = await unitOfWork.Organization.Departments.Query()
            .Where(department => department.TenantId == tenantId && departmentIds.Contains(department.Id))
            .Select(department => new { department.Id, department.Name })
            .ToDictionaryAsync(department => department.Id, department => department.Name, ct);

        var names = await EmployeeNamesAsync(tenantId,
            teams.SelectMany(team => new[] { team.HeadEmployeeId, team.AssistantHeadEmployeeId }), ct);

        return teams.Select(team => new TeamListItemDto(
            team.Id, team.Name, team.Code, team.DepartmentId,
            team.DepartmentId is { } departmentId ? departmentNames.GetValueOrDefault(departmentId) : null,
            team.HeadEmployeeId,
            team.HeadEmployeeId is { } leaderId ? names.GetValueOrDefault(leaderId) : null,
            team.AssistantHeadEmployeeId is { } assistantId ? names.GetValueOrDefault(assistantId) : null,
            team.Status.ToString(), team.Category, team.Location, team.WorkMode,
            memberCounts.GetValueOrDefault(team.Id), team.Status == TeamStatus.Archived,
            team.CreatedAt, team.UpdatedAt)).ToList();
    }

    private async Task<Dictionary<Guid, string>> EmployeeNamesAsync(
        Guid tenantId, IEnumerable<Guid?> employeeIds, CancellationToken ct)
    {
        var ids = employeeIds.Where(id => id.HasValue).Select(id => id!.Value).Distinct().ToList();
        if (ids.Count == 0)
            return [];

        return await unitOfWork.Organization.Query()
            .Where(employee => employee.TenantId == tenantId && ids.Contains(employee.Id))
            .Select(employee => new { employee.Id, employee.FirstName, employee.LastName })
            .ToDictionaryAsync(
                employee => employee.Id,
                employee => (employee.FirstName + " " + employee.LastName).Trim(), ct);
    }

    private IQueryable<OrganizationalUnit> Sort(
        IQueryable<OrganizationalUnit> teams, PageQuery query) =>
        query.SortBy?.Trim().ToLowerInvariant() switch
        {
            "code" => query.Descending
                ? teams.OrderByDescending(team => team.Code)
                : teams.OrderBy(team => team.Code),
            "status" => query.Descending
                ? teams.OrderByDescending(team => team.Status).ThenBy(team => team.Name)
                : teams.OrderBy(team => team.Status).ThenBy(team => team.Name),
            "created" or "createdat" => query.Descending
                ? teams.OrderByDescending(team => team.CreatedAt)
                : teams.OrderBy(team => team.CreatedAt),
            "updated" or "updatedat" => query.Descending
                ? teams.OrderByDescending(team => team.UpdatedAt)
                : teams.OrderBy(team => team.UpdatedAt),
            _ => query.Descending
                ? teams.OrderByDescending(team => team.Name)
                : teams.OrderBy(team => team.Name)
        };

    private async Task LogAsync(
        Guid? departmentId, string action, Guid teamId, string details,
        string? previousValue, string? newValue, CancellationToken ct)
    {
        if (departmentId is not { } id)
            return;

        await unitOfWork.Organization.DepartmentHistory.AddAsync(new DepartmentHistory
        {
            TenantId = currentUser.RequireTenantId(),
            DepartmentId = id,
            Action = action,
            Entity = "Team",
            EntityId = teamId,
            Details = details,
            PreviousValue = previousValue,
            NewValue = newValue,
            PerformedBy = currentUser.Email ?? "system",
            PerformedByUserId = currentUser.UserId,
            OccurredAt = clock.UtcNow
        }, ct);
    }

    private static string RequireName(string? name) =>
        string.IsNullOrWhiteSpace(name)
            ? throw Invalid("name", "Team name is required")
            : name.Trim();

    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static AppValidationException Invalid(string field, string message) =>
        new(new Dictionary<string, string[]> { [field] = [message] });
}
