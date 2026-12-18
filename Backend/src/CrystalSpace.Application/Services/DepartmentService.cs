using System.Text;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces;
using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Application.Interfaces.Services;
using CrystalSpace.Application.Mappings;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Application.Services;

/// <summary>
/// Owns the organizational structure: department lifecycle, hierarchy, leadership
/// and employee movement between departments. Employees stay in the Employee module;
/// this service only writes the canonical <c>Employee.DepartmentId</c> relation and
/// records the transfer.
/// </summary>
public sealed class DepartmentService(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock) : IDepartmentService
{
    private static readonly EmployeeStatus[] WorkingStatuses =
    [
        EmployeeStatus.Active, EmployeeStatus.Probation, EmployeeStatus.OnLeave, EmployeeStatus.NoticePeriod
    ];

    // ------------------------------------------------------------ reads

    public async Task<PagedResult<DepartmentListItemDto>> GetPagedAsync(
        DepartmentQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var context = await LoadContextAsync(tenantId, ct);

        var items = context.Departments.Where(department => InScope(context, department));

        if (query.ArchivedOnly == true)
            items = items.Where(department => department.Status == DepartmentStatus.Archived);
        else if (!query.IncludeArchived)
            items = items.Where(department => department.Status != DepartmentStatus.Archived);

        if (query.Status is { } status)
            items = items.Where(department => department.Status == status);

        if (query.ParentDepartmentId is { } parentId)
            items = items.Where(department => department.ParentDepartmentId == parentId);

        if (query.ManagerEmployeeId is { } managerId)
            items = items.Where(department => department.ManagerEmployeeId == managerId);

        if (query.WithoutManager == true)
            items = items.Where(department => department.ManagerEmployeeId == null);

        if (!string.IsNullOrWhiteSpace(query.Category))
        {
            var category = query.Category.Trim().ToLowerInvariant();
            items = items.Where(department => department.Category != null &&
                                              department.Category.ToLower() == category);
        }

        if (!string.IsNullOrWhiteSpace(query.Location))
        {
            var location = query.Location.Trim().ToLowerInvariant();
            items = items.Where(department =>
                (department.Location != null && department.Location.ToLower().Contains(location)) ||
                (department.OfficeLocation != null && department.OfficeLocation.ToLower().Contains(location)));
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            items = items.Where(department =>
                department.Name.ToLower().Contains(term) ||
                department.Code.ToLower().Contains(term) ||
                (department.Description != null && department.Description.ToLower().Contains(term)) ||
                (department.Category != null && department.Category.ToLower().Contains(term)) ||
                (department.Email != null && department.Email.ToLower().Contains(term)) ||
                (department.CostCenterCode != null && department.CostCenterCode.ToLower().Contains(term)));
        }

        var ordered = Sort(items, query, context).ToList();
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize;
        var total = ordered.Count;

        return new PagedResult<DepartmentListItemDto>(
            ordered.Skip((page - 1) * pageSize).Take(pageSize)
                .Select(department => ToListItem(department, context))
                .ToList(),
            page,
            pageSize,
            total);
    }

    public async Task<DepartmentDetailDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var context = await LoadContextAsync(tenantId, ct);

        var department = context.Departments.FirstOrDefault(item => item.Id == id)
            ?? throw new NotFoundException("Department not found");

        if (!InScope(context, department))
            throw new ForbiddenException("You do not have access to this department");

        return ToDetail(department, context);
    }

    public async Task<DepartmentDashboardDto> GetDashboardAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var context = await LoadContextAsync(tenantId, ct);

        var scoped = context.Departments.Where(department => InScope(context, department)).ToList();
        var live = scoped.Where(department => department.Status != DepartmentStatus.Archived).ToList();
        var monthStart = new DateTime(clock.UtcNow.Year, clock.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var unassignedEmployees = await unitOfWork.Organization.Query()
            .Where(employee => employee.TenantId == tenantId && employee.ArchivedAt == null)
            .CountAsync(employee => !live.Select(department => department.Id).Contains(employee.DepartmentId), ct);

        var activity = await LoadActivityAsync(tenantId, null, 12, ct);

        var attention = new List<DepartmentAttentionDto>();
        foreach (var department in live.Where(department => department.ManagerEmployeeId == null))
            attention.Add(new DepartmentAttentionDto(
                department.Id, department.Name, "No department head assigned", "warning"));

        foreach (var department in live.Where(department => context.EmployeeCounts.GetValueOrDefault(department.Id) == 0))
            attention.Add(new DepartmentAttentionDto(
                department.Id, department.Name, "No employees in this department", "info"));

        foreach (var department in live.Where(department =>
                     department.Status == DepartmentStatus.Draft && department.CreatedAt < clock.UtcNow.AddDays(-30)))
            attention.Add(new DepartmentAttentionDto(
                department.Id, department.Name, "Draft department has not been activated", "info"));

        foreach (var department in scoped.Where(department =>
                     department.Status == DepartmentStatus.Archived &&
                     context.EmployeeCounts.GetValueOrDefault(department.Id) > 0))
            attention.Add(new DepartmentAttentionDto(
                department.Id, department.Name, "Archived department still holds employees", "danger"));

        return new DepartmentDashboardDto(
            TotalDepartments: scoped.Count,
            ActiveDepartments: live.Count(department => department.Status == DepartmentStatus.Active),
            InactiveDepartments: live.Count(department => department.Status == DepartmentStatus.Inactive),
            DraftDepartments: live.Count(department => department.Status == DepartmentStatus.Draft),
            ArchivedDepartments: scoped.Count(department => department.Status == DepartmentStatus.Archived),
            TotalEmployees: live.Sum(department => context.EmployeeCounts.GetValueOrDefault(department.Id)),
            DepartmentsWithoutManager: live.Count(department => department.ManagerEmployeeId == null),
            DepartmentsWithoutEmployees: live.Count(department => context.EmployeeCounts.GetValueOrDefault(department.Id) == 0),
            NewThisMonth: scoped.Count(department => department.CreatedAt >= monthStart),
            UnassignedEmployees: unassignedEmployees,
            ByCategory: GroupCount(live, department => department.Category ?? "Uncategorised"),
            HeadcountByDepartment: live
                .Select(department => new GroupCountDto(
                    department.Name, context.EmployeeCounts.GetValueOrDefault(department.Id)))
                .Where(group => group.Count > 0)
                .OrderByDescending(group => group.Count)
                .ThenBy(group => group.Label)
                .Take(10)
                .ToList(),
            RecentlyCreated: live.OrderByDescending(department => department.CreatedAt)
                .Take(5).Select(department => ToListItem(department, context)).ToList(),
            RecentlyUpdated: live.Where(department => department.UpdatedAt != null)
                .OrderByDescending(department => department.UpdatedAt)
                .Take(5).Select(department => ToListItem(department, context)).ToList(),
            WithoutManagers: live.Where(department => department.ManagerEmployeeId == null)
                .OrderBy(department => department.Name)
                .Take(10).Select(department => ToListItem(department, context)).ToList(),
            EmptyDepartments: live.Where(department => context.EmployeeCounts.GetValueOrDefault(department.Id) == 0)
                .OrderBy(department => department.Name)
                .Take(10).Select(department => ToListItem(department, context)).ToList(),
            RecentActivity: activity,
            NeedsAttention: attention.Take(12).ToList());
    }

    public async Task<IReadOnlyList<DepartmentNodeDto>> GetHierarchyAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var context = await LoadContextAsync(tenantId, ct);

        var visible = context.Departments
            .Where(department => department.Status != DepartmentStatus.Archived && InScope(context, department))
            .ToList();

        var children = visible.ToLookup(department => department.ParentDepartmentId);

        List<DepartmentNodeDto> Build(Guid? parentId) =>
            children[parentId]
                .OrderBy(department => department.Name)
                .Select(department => new DepartmentNodeDto(
                    department.Id,
                    department.Name,
                    department.Code,
                    department.Status.ToString(),
                    department.ManagerEmployeeId is { } managerId
                        ? context.EmployeeNames.GetValueOrDefault(managerId)
                        : null,
                    context.EmployeeCounts.GetValueOrDefault(department.Id),
                    context.Levels.GetValueOrDefault(department.Id, 1),
                    Build(department.Id)))
                .ToList();

        var roots = Build(null);

        // A scoped caller may only see a subtree whose parent is out of scope; surface
        // those as roots so the tree is never empty for a department manager.
        if (roots.Count == 0 && visible.Count > 0)
            return visible.Select(department => new DepartmentNodeDto(
                department.Id, department.Name, department.Code, department.Status.ToString(),
                department.ManagerEmployeeId is { } managerId
                    ? context.EmployeeNames.GetValueOrDefault(managerId)
                    : null,
                context.EmployeeCounts.GetValueOrDefault(department.Id),
                context.Levels.GetValueOrDefault(department.Id, 1),
                [])).ToList();

        return roots;
    }

    public async Task<IReadOnlyList<DepartmentListItemDto>> GetChildrenAsync(
        Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var context = await LoadContextAsync(tenantId, ct);

        var department = context.Departments.FirstOrDefault(item => item.Id == id)
            ?? throw new NotFoundException("Department not found");

        if (!InScope(context, department))
            throw new ForbiddenException("You do not have access to this department");

        return context.Departments
            .Where(item => item.ParentDepartmentId == id && item.Status != DepartmentStatus.Archived)
            .OrderBy(item => item.Name)
            .Select(item => ToListItem(item, context))
            .ToList();
    }

    public async Task<string> GetNextCodeAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var codes = await unitOfWork.Organization.Departments.Query()
            .Where(department => department.TenantId == tenantId)
            .Select(department => department.Code)
            .ToListAsync(ct);

        return NextCode(codes);
    }

    public async Task<PagedResult<EmployeeDirectoryItemDto>> GetEmployeesAsync(
        Guid id, DepartmentEmployeeQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var context = await LoadContextAsync(tenantId, ct);

        var department = context.Departments.FirstOrDefault(item => item.Id == id)
            ?? throw new NotFoundException("Department not found");

        if (!InScope(context, department))
            throw new ForbiddenException("You do not have access to this department");

        IQueryable<Employee> employees = unitOfWork.Organization.Query()
            .Where(employee => employee.TenantId == tenantId && employee.DepartmentId == id)
            .Include(employee => employee.Department)
            .Include(employee => employee.Designation)
            .Include(employee => employee.Manager);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            employees = employees.Where(employee =>
                employee.FirstName.ToLower().Contains(term) ||
                employee.LastName.ToLower().Contains(term) ||
                employee.Email.ToLower().Contains(term) ||
                employee.EmployeeCode.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(query.Status) &&
            Enum.TryParse<EmployeeStatus>(query.Status.Trim(), ignoreCase: true, out var status))
            employees = employees.Where(employee => employee.Status == status);

        if (query.DesignationId is { } designationId)
            employees = employees.Where(employee => employee.DesignationId == designationId);

        var sorted = query.SortBy?.Trim().ToLowerInvariant() switch
        {
            "code" or "employeecode" => query.Descending
                ? employees.OrderByDescending(employee => employee.EmployeeCode)
                : employees.OrderBy(employee => employee.EmployeeCode),
            "joining" or "dateofjoining" => query.Descending
                ? employees.OrderByDescending(employee => employee.DateOfJoining)
                : employees.OrderBy(employee => employee.DateOfJoining),
            "status" => query.Descending
                ? employees.OrderByDescending(employee => employee.Status)
                : employees.OrderBy(employee => employee.Status),
            _ => query.Descending
                ? employees.OrderByDescending(employee => employee.FirstName).ThenByDescending(employee => employee.LastName)
                : employees.OrderBy(employee => employee.FirstName).ThenBy(employee => employee.LastName)
        };

        var paged = await sorted.ToPagedResultAsync(query.Page, query.PageSize, ct);
        return paged.Map(employee => employee.ToDirectoryDto());
    }

    // ------------------------------------------------------------ commands

    public async Task<DepartmentDetailDto> CreateAsync(
        CreateDepartmentRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var name = RequireName(request.Name);
        var status = request.Status ?? DepartmentStatus.Active;

        if (status == DepartmentStatus.Archived)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["status"] = ["Create the department first, then archive it"]
            });

        var code = string.IsNullOrWhiteSpace(request.Code)
            ? NextCode(await ExistingCodesAsync(tenantId, ct))
            : request.Code.Trim().ToUpperInvariant();

        await EnsureCodeIsFreeAsync(tenantId, code, null, ct);
        await EnsureNameIsFreeAsync(tenantId, name, null, ct);
        await EnsureHierarchyAsync(tenantId, request.ParentDepartmentId, null, ct);
        await EnsureEmployeesAsync(tenantId,
            [request.ManagerEmployeeId, request.AssistantManagerEmployeeId,
             request.AdministratorEmployeeId, request.ReportingManagerEmployeeId], ct);

        var department = new Department
        {
            TenantId = tenantId,
            Name = name,
            Code = code,
            Description = Clean(request.Description),
            Category = Clean(request.Category),
            LogoUrl = Clean(request.LogoUrl),
            Status = status,
            IsActive = status == DepartmentStatus.Active,
            ParentDepartmentId = request.ParentDepartmentId,
            ManagerEmployeeId = request.ManagerEmployeeId,
            AssistantManagerEmployeeId = request.AssistantManagerEmployeeId,
            AdministratorEmployeeId = request.AdministratorEmployeeId,
            ReportingManagerEmployeeId = request.ReportingManagerEmployeeId,
            Location = Clean(request.Location),
            OfficeLocation = Clean(request.OfficeLocation),
            CostCenterCode = Clean(request.CostCenterCode),
            Email = Clean(request.Email),
            ContactNumber = Clean(request.ContactNumber),
            EffectiveFrom = request.EffectiveFrom ?? clock.Today
        };

        await unitOfWork.Organization.Departments.AddAsync(department, ct);
        await AddHistoryAsync(department.Id, "Created", "Department", department.Id,
            $"Department '{department.Name}' created ({department.Status})", null, null, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return await GetAsync(department.Id, ct);
    }

    public async Task<DepartmentDetailDto> UpdateAsync(
        Guid id, UpdateDepartmentRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var department = await FindAsync(tenantId, id, tracked: true, ct);

        var name = RequireName(request.Name);
        var code = string.IsNullOrWhiteSpace(request.Code)
            ? department.Code
            : request.Code.Trim().ToUpperInvariant();

        var status = request.Status ?? department.Status;
        if (status == DepartmentStatus.Archived && department.Status != DepartmentStatus.Archived)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["status"] = ["Use the archive action so the reason is recorded"]
            });

        await EnsureCodeIsFreeAsync(tenantId, code, id, ct);
        await EnsureNameIsFreeAsync(tenantId, name, id, ct);
        await EnsureHierarchyAsync(tenantId, request.ParentDepartmentId, id, ct);
        await EnsureEmployeesAsync(tenantId,
            [request.ManagerEmployeeId, request.AssistantManagerEmployeeId,
             request.AdministratorEmployeeId, request.ReportingManagerEmployeeId], ct);

        var changed = new List<string>();

        if (department.Name != name) { department.Name = name; changed.Add("name"); }
        if (department.Code != code) { department.Code = code; changed.Add("code"); }

        if (Apply(changed, "description", department.Description, Clean(request.Description), out var description))
            department.Description = description;

        if (Apply(changed, "category", department.Category, Clean(request.Category), out var category))
            department.Category = category;

        if (Apply(changed, "logo", department.LogoUrl, Clean(request.LogoUrl), out var logo))
            department.LogoUrl = logo;

        if (Apply(changed, "location", department.Location, Clean(request.Location), out var location))
            department.Location = location;

        if (Apply(changed, "office location", department.OfficeLocation, Clean(request.OfficeLocation), out var office))
            department.OfficeLocation = office;

        if (Apply(changed, "cost center", department.CostCenterCode, Clean(request.CostCenterCode), out var costCenter))
            department.CostCenterCode = costCenter;

        if (Apply(changed, "email", department.Email, Clean(request.Email), out var email))
            department.Email = email;

        if (Apply(changed, "contact number", department.ContactNumber, Clean(request.ContactNumber), out var contact))
            department.ContactNumber = contact;

        if (department.EffectiveFrom != request.EffectiveFrom && request.EffectiveFrom is { } effectiveFrom)
        {
            department.EffectiveFrom = effectiveFrom;
            changed.Add("effective date");
        }

        if (department.ParentDepartmentId != request.ParentDepartmentId)
        {
            var previousName = await DepartmentNameAsync(tenantId, department.ParentDepartmentId, ct);
            department.ParentDepartmentId = request.ParentDepartmentId;
            var newName = await DepartmentNameAsync(tenantId, request.ParentDepartmentId, ct);
            await AddHistoryAsync(department.Id, "HierarchyChanged", "Hierarchy", department.Id,
                $"Parent department changed from {previousName ?? "top level"} to {newName ?? "top level"}",
                previousName, newName, ct);
        }

        if (department.ManagerEmployeeId != request.ManagerEmployeeId)
        {
            var previous = await EmployeeNameAsync(tenantId, department.ManagerEmployeeId, ct);
            department.ManagerEmployeeId = request.ManagerEmployeeId;
            var next = await EmployeeNameAsync(tenantId, request.ManagerEmployeeId, ct);
            await AddHistoryAsync(department.Id, "ManagerChanged", "Leadership", department.Id,
                $"Department head changed from {previous ?? "unassigned"} to {next ?? "unassigned"}",
                previous, next, ct);
        }

        if (department.AssistantManagerEmployeeId != request.AssistantManagerEmployeeId)
            department.AssistantManagerEmployeeId = request.AssistantManagerEmployeeId;

        if (department.AdministratorEmployeeId != request.AdministratorEmployeeId)
            department.AdministratorEmployeeId = request.AdministratorEmployeeId;

        if (department.ReportingManagerEmployeeId != request.ReportingManagerEmployeeId)
            department.ReportingManagerEmployeeId = request.ReportingManagerEmployeeId;

        if (department.Status != status)
        {
            await AddHistoryAsync(department.Id, "StatusChanged", "Department", department.Id,
                $"Status changed from {department.Status} to {status}", department.Status.ToString(), status.ToString(), ct);
            department.Status = status;
        }

        department.IsActive = department.Status == DepartmentStatus.Active;
        department.UpdatedAt = clock.UtcNow;

        if (changed.Count > 0)
            await AddHistoryAsync(department.Id, "Updated", "Department", department.Id,
                $"Updated {string.Join(", ", changed)}", null, null, ct);

        await unitOfWork.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    public async Task<DepartmentDetailDto> ChangeStatusAsync(
        Guid id, ChangeDepartmentStatusRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var department = await FindAsync(tenantId, id, tracked: true, ct);

        if (request.Status == DepartmentStatus.Archived)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["status"] = ["Use the archive action so the reason is recorded"]
            });

        if (department.Status == DepartmentStatus.Archived)
            throw new BusinessRuleException("Restore the department before changing its status");

        if (department.Status == request.Status)
            return await GetAsync(id, ct);

        var previous = department.Status;
        department.Status = request.Status;
        department.IsActive = request.Status == DepartmentStatus.Active;
        department.UpdatedAt = clock.UtcNow;

        await AddHistoryAsync(department.Id, "StatusChanged", "Department", department.Id,
            Clean(request.Reason) ?? $"Status changed from {previous} to {request.Status}",
            previous.ToString(), request.Status.ToString(), ct);

        await unitOfWork.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    public async Task<DepartmentDetailDto> ArchiveAsync(
        Guid id, ArchiveDepartmentRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var department = await FindAsync(tenantId, id, tracked: true, ct);

        if (department.Status == DepartmentStatus.Archived)
            return await GetAsync(id, ct);

        var children = await unitOfWork.Organization.Departments.Query()
            .Where(item => item.TenantId == tenantId &&
                           item.ParentDepartmentId == id &&
                           item.Status != DepartmentStatus.Archived)
            .Select(item => item.Name)
            .ToListAsync(ct);

        if (children.Count > 0)
            throw new BusinessRuleException(
                $"Reparent or archive {children.Count} child department(s) first: {string.Join(", ", children.Take(3))}");

        var employees = await unitOfWork.Organization.CountAsync(
            employee => employee.TenantId == tenantId && employee.DepartmentId == id, ct);

        if (employees > 0)
            throw new BusinessRuleException(
                $"Transfer the {employees} employee(s) in this department before archiving it");

        var previous = department.Status;
        department.Status = DepartmentStatus.Archived;
        department.IsActive = false;
        department.ArchivedAt = clock.UtcNow;
        department.ArchivedByUserId = currentUser.UserId;
        department.ArchiveReason = Clean(request.Reason);
        department.UpdatedAt = clock.UtcNow;

        await AddHistoryAsync(department.Id, "Archived", "Department", department.Id,
            Clean(request.Reason) ?? "Department archived", previous.ToString(), "Archived", ct);

        await unitOfWork.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    public async Task<DepartmentDetailDto> RestoreAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var department = await FindAsync(tenantId, id, tracked: true, ct);

        if (department.Status != DepartmentStatus.Archived)
            return await GetAsync(id, ct);

        department.Status = DepartmentStatus.Active;
        department.IsActive = true;
        department.ArchivedAt = null;
        department.ArchivedByUserId = null;
        department.ArchiveReason = null;
        department.UpdatedAt = clock.UtcNow;

        await AddHistoryAsync(department.Id, "Restored", "Department", department.Id,
            "Department restored to active", "Archived", "Active", ct);

        await unitOfWork.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    public async Task<OperationResult> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var department = await FindAsync(tenantId, id, tracked: true, ct);

        if (await unitOfWork.Organization.ExistsAsync(
                employee => employee.TenantId == tenantId && employee.DepartmentId == id, ct))
            throw new BusinessRuleException("Transfer employees out of this department before deleting it");

        if (await unitOfWork.Organization.Departments.ExistsAsync(
                item => item.TenantId == tenantId && item.ParentDepartmentId == id, ct))
            throw new BusinessRuleException("Delete or reparent child departments first");

        if (await unitOfWork.Organization.OrganizationalUnits.ExistsAsync(
                unit => unit.TenantId == tenantId && unit.DepartmentId == id, ct))
            throw new BusinessRuleException(
                "Move the teams out of this department before deleting it");

        if (await unitOfWork.Organization.DepartmentTransfers.ExistsAsync(
                transfer => transfer.TenantId == tenantId && transfer.ToDepartmentId == id, ct))
            throw new BusinessRuleException(
                "This department has transfer history and must be archived instead of deleted");

        var history = await unitOfWork.Organization.DepartmentHistory.Query(false)
            .Where(entry => entry.TenantId == tenantId && entry.DepartmentId == id)
            .ToListAsync(ct);

        if (history.Count > 0)
            unitOfWork.Organization.DepartmentHistory.RemoveRange(history);

        unitOfWork.Organization.Departments.Remove(department);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Department deleted");
    }

    public async Task<DepartmentDetailDto> AssignLeadershipAsync(
        Guid id, AssignDepartmentLeadershipRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var department = await FindAsync(tenantId, id, tracked: true, ct);

        await EnsureEmployeesAsync(tenantId,
            [request.ManagerEmployeeId, request.AssistantManagerEmployeeId,
             request.AdministratorEmployeeId, request.ReportingManagerEmployeeId], ct);

        var changes = new List<string>();

        if (department.ManagerEmployeeId != request.ManagerEmployeeId)
        {
            var previous = await EmployeeNameAsync(tenantId, department.ManagerEmployeeId, ct);
            department.ManagerEmployeeId = request.ManagerEmployeeId;
            var next = await EmployeeNameAsync(tenantId, request.ManagerEmployeeId, ct);
            changes.Add("head");
            await AddHistoryAsync(department.Id, "ManagerChanged", "Leadership", department.Id,
                $"Department head changed from {previous ?? "unassigned"} to {next ?? "unassigned"}",
                previous, next, ct);
        }

        if (department.AssistantManagerEmployeeId != request.AssistantManagerEmployeeId)
        {
            department.AssistantManagerEmployeeId = request.AssistantManagerEmployeeId;
            changes.Add("assistant head");
        }

        if (department.AdministratorEmployeeId != request.AdministratorEmployeeId)
        {
            department.AdministratorEmployeeId = request.AdministratorEmployeeId;
            changes.Add("administrator");
        }

        if (department.ReportingManagerEmployeeId != request.ReportingManagerEmployeeId)
        {
            department.ReportingManagerEmployeeId = request.ReportingManagerEmployeeId;
            changes.Add("reporting manager");
        }

        if (changes.Count > 0)
        {
            department.UpdatedAt = clock.UtcNow;
            await AddHistoryAsync(department.Id, "LeadershipUpdated", "Leadership", department.Id,
                $"Leadership updated: {string.Join(", ", changes)}", null, null, ct);
        }

        await unitOfWork.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    public async Task<DepartmentAssignmentResultDto> AssignEmployeesAsync(
        Guid id, AssignDepartmentEmployeesRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var department = await FindAsync(tenantId, id, tracked: true, ct);

        if (department.Status == DepartmentStatus.Archived)
            throw new BusinessRuleException("Restore the department before assigning employees");

        if (request.EmployeeIds.Count == 0)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["employeeIds"] = ["Select at least one employee"]
            });

        var ids = request.EmployeeIds.Distinct().ToList();

        if (request.ManagerEmployeeId is { } managerId)
            await EnsureEmployeesAsync(tenantId, [managerId], ct);

        Guid? teamId = null;
        if (request.TeamId is { } requestedTeam)
        {
            var teamExists = await unitOfWork.Organization.OrganizationalUnits.ExistsAsync(
                unit => unit.Id == requestedTeam && unit.TenantId == tenantId, ct);

            if (!teamExists)
                throw new AppValidationException(new Dictionary<string, string[]>
                {
                    ["teamId"] = ["Team was not found in this workspace"]
                });

            teamId = requestedTeam;
        }

        var employees = await unitOfWork.Organization.Query(false)
            .Where(employee => employee.TenantId == tenantId && ids.Contains(employee.Id))
            .ToListAsync(ct);

        var effectiveDate = request.EffectiveDate ?? clock.Today;
        var moved = 0;
        var unchanged = 0;
        var skipped = new List<string>();

        foreach (var employeeId in ids)
        {
            var employee = employees.FirstOrDefault(item => item.Id == employeeId);

            if (employee is null)
            {
                skipped.Add($"{employeeId}: employee not found");
                continue;
            }

            var managerChanged = request.ManagerEmployeeId is { } newManager && employee.ManagerId != newManager;
            var teamChanged = teamId is { } newTeam && employee.TeamId != newTeam;

            if (employee.DepartmentId == id && !managerChanged && !teamChanged)
            {
                unchanged++;
                continue;
            }

            var fromDepartmentId = employee.DepartmentId;
            employee.DepartmentId = id;

            if (managerChanged && request.ManagerEmployeeId is { } managerEmployeeId)
                employee.ManagerId = managerEmployeeId;

            if (teamChanged)
                employee.TeamId = teamId;

            employee.UpdatedAt = clock.UtcNow;
            moved++;

            await unitOfWork.Organization.DepartmentTransfers.AddAsync(new DepartmentTransfer
            {
                TenantId = tenantId,
                EmployeeId = employee.Id,
                FromDepartmentId = fromDepartmentId,
                ToDepartmentId = id,
                ManagerEmployeeId = request.ManagerEmployeeId,
                EffectiveDate = effectiveDate,
                Reason = Clean(request.Reason),
                PerformedBy = currentUser.Email ?? "system",
                PerformedByUserId = currentUser.UserId
            }, ct);

            await unitOfWork.Organization.History.AddAsync(new EmployeeHistory
            {
                TenantId = tenantId,
                EmployeeId = employee.Id,
                Action = fromDepartmentId == id ? "DepartmentUpdated" : "DepartmentTransferred",
                Entity = "Employment",
                EntityId = id,
                Details = fromDepartmentId == id
                    ? $"Assigned within department '{department.Name}'"
                    : $"Transferred to department '{department.Name}'",
                PreviousValue = await DepartmentNameAsync(tenantId, fromDepartmentId, ct),
                NewValue = department.Name,
                PerformedBy = currentUser.Email ?? "system",
                PerformedByUserId = currentUser.UserId,
                OccurredAt = clock.UtcNow
            }, ct);
        }

        if (moved > 0)
        {
            department.UpdatedAt = clock.UtcNow;
            await AddHistoryAsync(department.Id, "EmployeesAssigned", "Employees", department.Id,
                $"{moved} employee(s) assigned to the department", null, moved.ToString(), ct);
        }

        await unitOfWork.SaveChangesAsync(ct);

        return new DepartmentAssignmentResultDto(moved, unchanged, skipped);
    }

    // ------------------------------------------------------------ activity

    public async Task<IReadOnlyList<DepartmentActivityDto>> GetActivityAsync(
        Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var context = await LoadContextAsync(tenantId, ct);

        var department = context.Departments.FirstOrDefault(item => item.Id == id)
            ?? throw new NotFoundException("Department not found");

        if (!InScope(context, department))
            throw new ForbiddenException("You do not have access to this department");

        return await LoadActivityAsync(tenantId, id, 200, ct);
    }

    public async Task<IReadOnlyList<DepartmentTransferDto>> GetTransfersAsync(
        Guid? departmentId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var query = unitOfWork.Organization.DepartmentTransfers.Query()
            .Where(transfer => transfer.TenantId == tenantId);

        if (departmentId is { } filter)
            query = query.Where(transfer => transfer.ToDepartmentId == filter);

        var transfers = await query
            .OrderByDescending(transfer => transfer.CreatedAt)
            .Take(200)
            .ToListAsync(ct);

        if (transfers.Count == 0)
            return [];

        var names = await unitOfWork.Organization.Query()
            .Where(employee => transfers.Select(item => item.EmployeeId).Contains(employee.Id))
            .Select(employee => new { employee.Id, employee.FirstName, employee.LastName, employee.EmployeeCode })
            .ToDictionaryAsync(employee => employee.Id, employee => employee, ct);

        var departmentNames = await unitOfWork.Organization.Departments.Query()
            .Where(department => department.TenantId == tenantId)
            .Select(department => new { department.Id, department.Name })
            .ToDictionaryAsync(department => department.Id, department => department.Name, ct);

        var managerNames = await unitOfWork.Organization.Query()
            .Where(employee => employee.TenantId == tenantId &&
                               transfers.Select(item => item.ManagerEmployeeId).Contains(employee.Id))
            .Select(employee => new { employee.Id, employee.FirstName, employee.LastName })
            .ToDictionaryAsync(
                employee => employee.Id,
                employee => (employee.FirstName + " " + employee.LastName).Trim(), ct);

        return transfers.Select(transfer =>
        {
            var employee = names.GetValueOrDefault(transfer.EmployeeId);

            return new DepartmentTransferDto(
                transfer.Id,
                transfer.EmployeeId,
                employee is null ? "Unknown employee" : $"{employee.FirstName} {employee.LastName}".Trim(),
                employee?.EmployeeCode ?? string.Empty,
                transfer.FromDepartmentId,
                transfer.FromDepartmentId is { } fromId ? departmentNames.GetValueOrDefault(fromId) : null,
                transfer.ToDepartmentId,
                departmentNames.GetValueOrDefault(transfer.ToDepartmentId) ?? string.Empty,
                transfer.ManagerEmployeeId,
                transfer.ManagerEmployeeId is { } managerId ? managerNames.GetValueOrDefault(managerId) : null,
                transfer.EffectiveDate,
                transfer.Reason,
                transfer.PerformedBy,
                transfer.CreatedAt);
        }).ToList();
    }

    public async Task<byte[]> ExportCsvAsync(DepartmentQuery query, CancellationToken ct = default)
    {
        var page = await GetPagedAsync(new DepartmentQuery
        {
            Search = query.Search,
            Status = query.Status,
            ParentDepartmentId = query.ParentDepartmentId,
            ManagerEmployeeId = query.ManagerEmployeeId,
            Category = query.Category,
            WithoutManager = query.WithoutManager,
            IncludeArchived = query.IncludeArchived,
            ArchivedOnly = query.ArchivedOnly,
            SortBy = query.SortBy,
            Descending = query.Descending,
            Page = 1,
            PageSize = 200
        }, ct);

        var csv = new StringBuilder();
        csv.AppendLine("Code,Name,Status,Category,Parent,Head,Employees,Children,Level,Location,Cost center,Email,Contact,Created");

        foreach (var department in page.Items)
        {
            csv.AppendLine(string.Join(',',
                Csv(department.Code),
                Csv(department.Name),
                Csv(department.Status),
                Csv(department.Category),
                Csv(department.ParentName),
                Csv(department.ManagerName),
                department.EmployeeCount,
                department.ChildCount,
                department.Level,
                Csv(department.Location),
                Csv(department.CostCenterCode),
                Csv(department.Email),
                Csv(department.ContactNumber),
                Csv(department.CreatedAt.ToString("yyyy-MM-dd"))));
        }

        return Encoding.UTF8.GetBytes(csv.ToString());
    }

    // ------------------------------------------------------------ helpers

    private sealed record DepartmentContext(
        Guid TenantId,
        IReadOnlyList<Department> Departments,
        IReadOnlyList<Guid> AllowedIds,
        bool CanManageAll,
        Dictionary<Guid, int> EmployeeCounts,
        Dictionary<Guid, int> ActiveCounts,
        Dictionary<Guid, int> ChildCounts,
        Dictionary<Guid, int> TeamCounts,
        Dictionary<Guid, string> EmployeeNames,
        Dictionary<Guid, int> Levels,
        Dictionary<Guid, string> DepartmentNames);

    private async Task<DepartmentContext> LoadContextAsync(Guid tenantId, CancellationToken ct)
    {
        var departments = await unitOfWork.Organization.Departments.Query()
            .Where(department => department.TenantId == tenantId)
            .OrderBy(department => department.Name)
            .ToListAsync(ct);

        var employeeRows = await unitOfWork.Organization.Query()
            .Where(employee => employee.TenantId == tenantId)
            .Select(employee => new { employee.Id, employee.FirstName, employee.LastName, employee.DepartmentId, employee.Status })
            .ToListAsync(ct);

        var counts = employeeRows
            .GroupBy(employee => employee.DepartmentId)
            .ToDictionary(group => group.Key, group => group.Count());

        var activeCounts = employeeRows
            .Where(employee => WorkingStatuses.Contains(employee.Status))
            .GroupBy(employee => employee.DepartmentId)
            .ToDictionary(group => group.Key, group => group.Count());

        var childCounts = departments
            .Where(department => department.ParentDepartmentId != null)
            .GroupBy(department => department.ParentDepartmentId!.Value)
            .ToDictionary(group => group.Key, group => group.Count());

        var teamCounts = await unitOfWork.Organization.OrganizationalUnits.Query()
            .Where(unit => unit.TenantId == tenantId &&
                           unit.Type == OrganizationalUnit.TeamType &&
                           unit.Status != TeamStatus.Archived &&
                           unit.DepartmentId != null)
            .GroupBy(unit => unit.DepartmentId!.Value)
            .Select(group => new { DepartmentId = group.Key, Count = group.Count() })
            .ToDictionaryAsync(item => item.DepartmentId, item => item.Count, ct);

        var employeeNames = employeeRows.ToDictionary(
            employee => employee.Id,
            employee => $"{employee.FirstName} {employee.LastName}".Trim());

        var levels = new Dictionary<Guid, int>();
        var byId = departments.ToDictionary(department => department.Id);

        int LevelOf(Guid departmentId, int guard = 0)
        {
            if (levels.TryGetValue(departmentId, out var known))
                return known;

            if (guard > 20 || !byId.TryGetValue(departmentId, out var department))
                return 1;

            var level = department.ParentDepartmentId is { } parentId
                ? LevelOf(parentId, guard + 1) + 1
                : 1;

            levels[departmentId] = level;
            return level;
        }

        foreach (var department in departments)
            LevelOf(department.Id);

        var canManageAll = currentUser.IsPlatformAdmin ||
                           currentUser.HasPermission(PermissionCatalog.DepartmentsManage);
        var allowed = await AllowedDepartmentIdsAsync(tenantId, departments, canManageAll, ct);

        return new DepartmentContext(
            tenantId,
            departments,
            allowed,
            canManageAll,
            counts,
            activeCounts,
            childCounts,
            teamCounts,
            employeeNames,
            levels,
            departments.ToDictionary(department => department.Id, department => department.Name));
    }

    /// <summary>
    /// Callers without organization-wide management only see the departments they head
    /// (and their subtrees) or belong to. The list is never trusted from the client.
    /// </summary>
    private async Task<List<Guid>> AllowedDepartmentIdsAsync(
        Guid tenantId, IReadOnlyList<Department> departments, bool canManageAll, CancellationToken ct)
    {
        if (canManageAll)
            return [];

        var currentEmployee = currentUser.UserId is { } userId
            ? await unitOfWork.Organization.GetByUserIdAsync(userId, ct)
            : null;

        var roots = new HashSet<Guid>();

        if (currentEmployee is not null)
        {
            foreach (var department in departments.Where(department =>
                         department.ManagerEmployeeId == currentEmployee.Id ||
                         department.AssistantManagerEmployeeId == currentEmployee.Id))
                roots.Add(department.Id);

            if (departments.Any(department => department.Id == currentEmployee.DepartmentId))
                roots.Add(currentEmployee.DepartmentId);
        }

        var allowed = new HashSet<Guid>(roots);
        var children = departments.ToLookup(department => department.ParentDepartmentId);
        var queue = new Queue<Guid>(roots);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var child in children[current])
            {
                if (allowed.Add(child.Id))
                    queue.Enqueue(child.Id);
            }
        }

        return allowed.ToList();
    }

    private static bool InScope(DepartmentContext context, Department department) =>
        context.CanManageAll || context.AllowedIds.Contains(department.Id);

    private static IEnumerable<Department> Sort(
        IEnumerable<Department> departments, PageQuery query, DepartmentContext context)
    {
        var descending = query.Descending;

        return query.SortBy?.Trim().ToLowerInvariant() switch
        {
            "code" => descending
                ? departments.OrderByDescending(department => department.Code)
                : departments.OrderBy(department => department.Code),
            "status" => descending
                ? departments.OrderByDescending(department => department.Status).ThenBy(department => department.Name)
                : departments.OrderBy(department => department.Status).ThenBy(department => department.Name),
            "employees" or "employeecount" => descending
                ? departments.OrderByDescending(department => context.EmployeeCounts.GetValueOrDefault(department.Id))
                : departments.OrderBy(department => context.EmployeeCounts.GetValueOrDefault(department.Id)),
            "created" or "createdat" => descending
                ? departments.OrderByDescending(department => department.CreatedAt)
                : departments.OrderBy(department => department.CreatedAt),
            "updated" or "updatedat" => descending
                ? departments.OrderByDescending(department => department.UpdatedAt)
                : departments.OrderBy(department => department.UpdatedAt),
            "level" => descending
                ? departments.OrderByDescending(department => context.Levels.GetValueOrDefault(department.Id, 1))
                : departments.OrderBy(department => context.Levels.GetValueOrDefault(department.Id, 1)),
            _ => descending
                ? departments.OrderByDescending(department => department.Name)
                : departments.OrderBy(department => department.Name)
        };
    }

    private static DepartmentListItemDto ToListItem(Department department, DepartmentContext context) =>
        new(
            department.Id,
            department.Name,
            department.Code,
            department.Description,
            department.Category,
            department.LogoUrl,
            department.Status.ToString(),
            department.ParentDepartmentId,
            department.ParentDepartmentId is { } parentId
                ? context.DepartmentNames.GetValueOrDefault(parentId)
                : null,
            department.ManagerEmployeeId,
            department.ManagerEmployeeId is { } managerId
                ? context.EmployeeNames.GetValueOrDefault(managerId)
                : null,
            department.Location,
            department.CostCenterCode,
            department.Email,
            department.ContactNumber,
            context.EmployeeCounts.GetValueOrDefault(department.Id),
            context.ChildCounts.GetValueOrDefault(department.Id),
            context.TeamCounts.GetValueOrDefault(department.Id),
            context.Levels.GetValueOrDefault(department.Id, 1),
            department.Status == DepartmentStatus.Archived,
            department.CreatedAt,
            department.UpdatedAt);

    private static IReadOnlyList<GroupCountDto> GroupCount<T>(
        IEnumerable<T> source, Func<T, string> selector) =>
        source
            .GroupBy(selector)
            .Select(group => new GroupCountDto(group.Key, group.Count()))
            .OrderByDescending(group => group.Count)
            .ThenBy(group => group.Label)
            .ToList();

    private DepartmentDetailDto ToDetail(Department department, DepartmentContext context)
    {
        string? NameOf(Guid? employeeId) =>
            employeeId is { } id ? context.EmployeeNames.GetValueOrDefault(id) : null;

        var children = context.Departments
            .Where(item => item.ParentDepartmentId == department.Id &&
                           item.Status != DepartmentStatus.Archived)
            .OrderBy(item => item.Name)
            .Select(item => ToListItem(item, context))
            .ToList();

        var leadership = new List<DepartmentLeaderDto>();
        foreach (var (employeeId, role) in new (Guid?, string)[]
                 {
                     (department.ManagerEmployeeId, "Department head"),
                     (department.AssistantManagerEmployeeId, "Assistant head"),
                     (department.AdministratorEmployeeId, "Administrator"),
                     (department.ReportingManagerEmployeeId, "Reporting manager")
                 })
        {
            if (employeeId is not { } id)
                continue;

            leadership.Add(new DepartmentLeaderDto(
                id,
                context.EmployeeNames.GetValueOrDefault(id) ?? "Unknown employee",
                role,
                null,
                null,
                string.Empty));
        }

        return new DepartmentDetailDto(
            department.Id,
            department.Name,
            department.Code,
            department.Description,
            department.Category,
            department.LogoUrl,
            department.Status.ToString(),
            department.ParentDepartmentId,
            department.ParentDepartmentId is { } parentId ? context.DepartmentNames.GetValueOrDefault(parentId) : null,
            department.ManagerEmployeeId,
            NameOf(department.ManagerEmployeeId),
            department.AssistantManagerEmployeeId,
            NameOf(department.AssistantManagerEmployeeId),
            department.AdministratorEmployeeId,
            NameOf(department.AdministratorEmployeeId),
            department.ReportingManagerEmployeeId,
            NameOf(department.ReportingManagerEmployeeId),
            department.Location,
            department.OfficeLocation,
            department.CostCenterCode,
            department.Email,
            department.ContactNumber,
            department.EffectiveFrom,
            department.Status == DepartmentStatus.Archived,
            department.ArchivedAt,
            department.ArchiveReason,
            context.EmployeeCounts.GetValueOrDefault(department.Id),
            context.ActiveCounts.GetValueOrDefault(department.Id),
            children.Count,
            context.TeamCounts.GetValueOrDefault(department.Id),
            context.Levels.GetValueOrDefault(department.Id, 1),
            department.CreatedAt,
            department.UpdatedAt,
            children,
            leadership);
    }

    private async Task<IReadOnlyList<DepartmentActivityDto>> LoadActivityAsync(
        Guid tenantId, Guid? departmentId, int take, CancellationToken ct)
    {
        var query = unitOfWork.Organization.DepartmentHistory.Query()
            .Where(entry => entry.TenantId == tenantId);

        if (departmentId is { } filter)
            query = query.Where(entry => entry.DepartmentId == filter);

        var entries = await query
            .OrderByDescending(entry => entry.OccurredAt)
            .Take(take)
            .ToListAsync(ct);

        return entries.Select(entry => new DepartmentActivityDto(
            entry.Id, entry.Action, entry.Entity, entry.EntityId, entry.Details,
            entry.PreviousValue, entry.NewValue, entry.PerformedBy, entry.OccurredAt)).ToList();
    }

    private async Task<Department> FindAsync(
        Guid tenantId, Guid id, bool tracked, CancellationToken ct) =>
        await unitOfWork.Organization.Departments.Query(!tracked)
            .FirstOrDefaultAsync(department => department.Id == id && department.TenantId == tenantId, ct)
        ?? throw new NotFoundException("Department not found");

    private async Task<List<string>> ExistingCodesAsync(Guid tenantId, CancellationToken ct) =>
        await unitOfWork.Organization.Departments.Query()
            .Where(department => department.TenantId == tenantId)
            .Select(department => department.Code)
            .ToListAsync(ct);

    private static string NextCode(IReadOnlyList<string> codes)
    {
        var numbers = codes
            .Where(code => code.StartsWith("DEP-", StringComparison.OrdinalIgnoreCase))
            .Select(code => int.TryParse(code.AsSpan(4), out var value) ? value : 0)
            .DefaultIfEmpty(0)
            .Max();

        return $"DEP-{numbers + 1:D3}";
    }

    private async Task EnsureCodeIsFreeAsync(Guid tenantId, string code, Guid? excludeId, CancellationToken ct)
    {
        var taken = await unitOfWork.Organization.Departments.Query().AnyAsync(
            department => department.TenantId == tenantId &&
                          department.Code.ToLower() == code.ToLower() &&
                          (excludeId == null || department.Id != excludeId), ct);

        if (taken)
            throw new ConflictException($"A department with code '{code}' already exists");
    }

    private async Task EnsureNameIsFreeAsync(Guid tenantId, string name, Guid? excludeId, CancellationToken ct)
    {
        var taken = await unitOfWork.Organization.Departments.Query().AnyAsync(
            department => department.TenantId == tenantId &&
                          department.Status != DepartmentStatus.Archived &&
                          department.Name.ToLower() == name.ToLower() &&
                          (excludeId == null || department.Id != excludeId), ct);

        if (taken)
            throw new ConflictException($"A department named '{name}' already exists");
    }

    private async Task EnsureHierarchyAsync(
        Guid tenantId, Guid? parentId, Guid? selfId, CancellationToken ct)
    {
        if (parentId is not { } id)
            return;

        if (selfId is { } current && current == id)
            throw new BusinessRuleException("A department cannot be its own parent");

        var departments = await unitOfWork.Organization.Departments.Query()
            .Where(department => department.TenantId == tenantId)
            .Select(department => new { department.Id, department.ParentDepartmentId, department.Status })
            .ToListAsync(ct);

        var parent = departments.FirstOrDefault(department => department.Id == id)
            ?? throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["parentDepartmentId"] = ["Parent department was not found in this workspace"]
            });

        if (parent.Status == DepartmentStatus.Archived)
            throw new BusinessRuleException("An archived department cannot be used as a parent");

        if (selfId is not { } subject)
            return;

        // Walk up from the requested parent; reaching the department means a cycle.
        var byId = departments.ToDictionary(department => department.Id);
        var cursor = parent.ParentDepartmentId;

        for (var guard = 0; guard < 50; guard++)
        {
            if (cursor is null)
                return;

            if (cursor == subject)
                throw new BusinessRuleException("This hierarchy would create a circular department relationship");

            cursor = byId.TryGetValue(cursor.Value, out var next) ? next.ParentDepartmentId : null;
        }

        throw new BusinessRuleException("The department hierarchy is too deep to validate");
    }

    private async Task EnsureEmployeesAsync(
        Guid tenantId, IEnumerable<Guid?> employeeIds, CancellationToken ct)
    {
        var ids = employeeIds.Where(id => id.HasValue).Select(id => id!.Value).Distinct().ToList();
        if (ids.Count == 0)
            return;

        var employees = await unitOfWork.Organization.Query()
            .Where(employee => employee.TenantId == tenantId && ids.Contains(employee.Id))
            .Select(employee => new { employee.Id, employee.Status, employee.ArchivedAt, employee.FirstName, employee.LastName })
            .ToListAsync(ct);

        if (employees.Count != ids.Count)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["managerEmployeeId"] = ["One or more selected employees were not found in this workspace"]
            });

        var ineligible = employees.FirstOrDefault(employee =>
            employee.ArchivedAt != null ||
            employee.Status is EmployeeStatus.Exited or EmployeeStatus.Terminated or
                EmployeeStatus.Resigned or EmployeeStatus.Suspended);

        if (ineligible is not null)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["managerEmployeeId"] =
                    [$"{ineligible.FirstName} {ineligible.LastName} is not an active employee and cannot lead a department"]
            });
    }

    private async Task<string?> EmployeeNameAsync(Guid tenantId, Guid? employeeId, CancellationToken ct)
    {
        if (employeeId is not { } id)
            return null;

        return await unitOfWork.Organization.Query()
            .Where(employee => employee.Id == id && employee.TenantId == tenantId)
            .Select(employee => employee.FirstName + " " + employee.LastName)
            .FirstOrDefaultAsync(ct);
    }

    private async Task<string?> DepartmentNameAsync(Guid tenantId, Guid? departmentId, CancellationToken ct)
    {
        if (departmentId is not { } id)
            return null;

        return await unitOfWork.Organization.Departments.Query()
            .Where(department => department.Id == id && department.TenantId == tenantId)
            .Select(department => department.Name)
            .FirstOrDefaultAsync(ct);
    }

    private async Task AddHistoryAsync(
        Guid departmentId, string action, string entity, Guid? entityId,
        string details, string? previousValue, string? newValue, CancellationToken ct) =>
        await unitOfWork.Organization.DepartmentHistory.AddAsync(new DepartmentHistory
        {
            TenantId = currentUser.RequireTenantId(),
            DepartmentId = departmentId,
            Action = action,
            Entity = entity,
            EntityId = entityId,
            Details = details,
            PreviousValue = previousValue,
            NewValue = newValue,
            PerformedBy = currentUser.Email ?? "system",
            PerformedByUserId = currentUser.UserId,
            OccurredAt = clock.UtcNow
        }, ct);

    /// <summary>Records a field change and hands back the value to assign.</summary>
    private static bool Apply(List<string> changed, string label, string? current, string? value, out string? next)
    {
        next = value;

        if (current == value)
            return false;

        changed.Add(label);
        return true;
    }

    private static string RequireName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["name"] = ["A department name is required"]
            });

        return name.Trim();
    }

    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string Csv(string? value)
    {
        var text = value ?? string.Empty;
        return text.Contains(',') || text.Contains('"') || text.Contains('\n')
            ? $"\"{text.Replace("\"", "\"\"")}\""
            : text;
    }
}
