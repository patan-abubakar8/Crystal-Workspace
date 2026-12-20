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

public sealed class ProjectService(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock) : IProjectService
{
    // ------------------------------------------------------------ projects

    public async Task<PagedResult<ProjectDto>> GetPagedAsync(PageQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var projects = unitOfWork.Projects.Query()
            .Where(p => p.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            projects = projects.Where(p =>
                p.Name.ToLower().Contains(term) ||
                p.Code.ToLower().Contains(term) ||
                (p.ClientName ?? string.Empty).ToLower().Contains(term));
        }

        var paged = await projects
            .OrderByDescending(p => p.CreatedAt)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        var stats = await ProjectStatsAsync(tenantId, paged.Items.Select(p => p.Id), ct);
        var managers = await EmployeeNamesAsync(
            paged.Items.Where(p => p.ManagerEmployeeId.HasValue).Select(p => p.ManagerEmployeeId!.Value), ct);

        return new PagedResult<ProjectDto>(
            paged.Items.Select(p =>
            {
                var stat = stats.GetValueOrDefault(p.Id);
                var dto = p.ToDto(stat.Members, stat.Tasks, stat.Completed);
                return p.ManagerEmployeeId is { } managerId
                    ? dto with { ManagerName = managers.GetValueOrDefault(managerId) }
                    : dto;
            }).ToList(),
            paged.Page, paged.PageSize, paged.TotalCount);
    }

    public async Task<ProjectDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var project = await FindProjectAsync(tenantId, id, ct);
        return await MapProjectAsync(tenantId, project, ct);
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var projectType = await GetActiveProjectTypeAsync(tenantId, request.ProjectType, ct);
        var code = request.Code.Trim();
        if (!request.CustomerId.HasValue)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["customerId"] = ["A customer is required"]
            });
        if (!await unitOfWork.Communication.Customers.ExistsAsync(
                c => c.Id == request.CustomerId.Value && c.TenantId == tenantId && c.IsActive, ct))
            throw new NotFoundException("Active customer not found");

        if (await unitOfWork.Projects.ExistsAsync(p => p.TenantId == tenantId && p.Code.ToLower() == code.ToLower(), ct))
            throw new ConflictException($"A project with code '{code}' already exists");

        if (request.EndDate is { } end && end < request.StartDate)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["endDate"] = ["End date cannot be earlier than the start date"]
            });

        await EnsureManagerAsync(tenantId, request.ManagerEmployeeId, ct);

        var project = new Project
        {
            TenantId = tenantId,
            Name = request.Name.Trim(),
            Code = code,
            ClientName = request.ClientName,
            CustomerId = request.CustomerId,
            Description = request.Description,
            Priority = request.Priority,
            ProjectType = projectType,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Status = ProjectStatus.Draft,
            BudgetedHours = request.BudgetedHours,
            BillableHoursBudget = request.BillableHoursBudget,
            BudgetAmount = request.BudgetAmount,
            HourlyRate = request.HourlyRate,
            ManagerEmployeeId = request.ManagerEmployeeId,
            DepartmentId = request.DepartmentId,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "USD" : request.Currency.Trim().ToUpperInvariant(),
            ClientPortalEnabled = request.ClientPortalEnabled,
            ClientApprovalRequired = request.ClientApprovalRequired
        };

        await unitOfWork.Projects.AddAsync(project, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return await GetAsync(project.Id, ct);
    }

    public async Task<ProjectDto> UpdateAsync(Guid id, UpdateProjectRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var project = await FindProjectAsync(tenantId, id, ct, tracked: true);
        if (!request.CustomerId.HasValue)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["customerId"] = ["A customer is required"]
            });
        if (!await unitOfWork.Communication.Customers.ExistsAsync(
                c => c.Id == request.CustomerId.Value && c.TenantId == tenantId && c.IsActive, ct))
            throw new NotFoundException("Active customer not found");

        await EnsureManagerAsync(tenantId, request.ManagerEmployeeId, ct);

        var requestedProjectType = NormalizeProjectTypeName(request.ProjectType);
        var projectType = string.Equals(
            requestedProjectType, project.ProjectType, StringComparison.OrdinalIgnoreCase)
            ? project.ProjectType
            : await GetActiveProjectTypeAsync(tenantId, requestedProjectType, ct);

        project.Name = request.Name.Trim();
        project.ClientName = request.ClientName;
        project.CustomerId = request.CustomerId;
        project.Description = request.Description;
        project.Priority = request.Priority;
        project.ProjectType = projectType;
        project.StartDate = request.StartDate;
        project.EndDate = request.EndDate;
        project.Status = request.Status;
        project.BudgetedHours = request.BudgetedHours;
        project.BillableHoursBudget = request.BillableHoursBudget;
        project.BudgetAmount = request.BudgetAmount;
        project.HourlyRate = request.HourlyRate;
        project.ManagerEmployeeId = request.ManagerEmployeeId;
        project.DepartmentId = request.DepartmentId;
        project.Currency = string.IsNullOrWhiteSpace(request.Currency) ? project.Currency : request.Currency.Trim().ToUpperInvariant();
        project.ClientPortalEnabled = request.ClientPortalEnabled;
        project.ClientApprovalRequired = request.ClientApprovalRequired;
        project.ProgressPercent = Math.Clamp(request.ProgressPercent, 0, 100);
        project.ProgressMethod = string.IsNullOrWhiteSpace(request.ProgressMethod) ? project.ProgressMethod : request.ProgressMethod.Trim();
        project.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    public async Task<IReadOnlyList<ProjectTypeOptionDto>> GetProjectTypesAsync(
        bool activeOnly, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var types = unitOfWork.Projects.TypeOptions.Query()
            .Where(type => type.TenantId == tenantId);
        if (activeOnly)
            types = types.Where(type => type.IsActive);

        return await types
            .OrderBy(type => type.Name)
            .Select(type => new ProjectTypeOptionDto(type.Id, type.Name, type.IsActive))
            .ToListAsync(ct);
    }

    public async Task<ProjectTypeOptionDto> CreateProjectTypeAsync(
        CreateProjectTypeOptionRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var name = NormalizeProjectTypeName(request.Name);
        var normalizedName = name.ToUpperInvariant();
        if (await unitOfWork.Projects.TypeOptions.ExistsAsync(
                type => type.TenantId == tenantId && type.NormalizedName == normalizedName, ct))
            throw new ConflictException($"A project type named '{name}' already exists");

        var type = new ProjectTypeOption
        {
            TenantId = tenantId,
            Name = name,
            NormalizedName = normalizedName,
            IsActive = true
        };
        await unitOfWork.Projects.TypeOptions.AddAsync(type, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return new ProjectTypeOptionDto(type.Id, type.Name, type.IsActive);
    }

    public async Task<ProjectTypeOptionDto> UpdateProjectTypeAsync(
        Guid id, UpdateProjectTypeOptionRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var type = await unitOfWork.Projects.TypeOptions.Query(asNoTracking: false)
            .FirstOrDefaultAsync(option => option.Id == id && option.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Project type not found");
        var name = NormalizeProjectTypeName(request.Name);
        var normalizedName = name.ToUpperInvariant();
        if (await unitOfWork.Projects.TypeOptions.ExistsAsync(
                option => option.TenantId == tenantId &&
                          option.Id != id &&
                          option.NormalizedName == normalizedName, ct))
            throw new ConflictException($"A project type named '{name}' already exists");

        if (!string.Equals(type.Name, name, StringComparison.Ordinal))
        {
            var projects = await unitOfWork.Projects.Query(asNoTracking: false)
                .Where(project => project.TenantId == tenantId &&
                                  project.ProjectType.Trim().ToUpper() == type.NormalizedName)
                .ToListAsync(ct);
            foreach (var project in projects)
            {
                project.ProjectType = name;
                project.UpdatedAt = clock.UtcNow;
            }
        }

        type.Name = name;
        type.NormalizedName = normalizedName;
        type.IsActive = request.IsActive;
        type.UpdatedAt = clock.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
        return new ProjectTypeOptionDto(type.Id, type.Name, type.IsActive);
    }

    private async Task<string> GetActiveProjectTypeAsync(
        Guid tenantId, string requestedName, CancellationToken ct)
    {
        var name = NormalizeProjectTypeName(requestedName);
        return await unitOfWork.Projects.TypeOptions.Query()
            .Where(type => type.TenantId == tenantId && type.IsActive &&
                           type.NormalizedName == name.ToUpperInvariant())
            .Select(type => type.Name)
            .FirstOrDefaultAsync(ct)
            ?? throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["projectType"] = ["Select an active project type"]
            });
    }

    private static string NormalizeProjectTypeName(string? name)
    {
        var normalized = name?.Trim() ?? string.Empty;
        if (normalized.Length is 0 or > 100)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["name"] = ["Project type name is required and must be 100 characters or fewer"]
            });
        return normalized;
    }

    public async Task<OperationResult> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var project = await FindProjectAsync(tenantId, id, ct, tracked: true);

        var tasks = await unitOfWork.Projects.Tasks.Query(false)
            .Where(t => t.TenantId == tenantId && t.ProjectId == id)
            .ToListAsync(ct);

        if (tasks.Count > 0)
            unitOfWork.Projects.Tasks.RemoveRange(tasks);

        var members = await unitOfWork.Projects.Members.Query(false)
            .Where(m => m.TenantId == tenantId && m.ProjectId == id)
            .ToListAsync(ct);

        if (members.Count > 0)
            unitOfWork.Projects.Members.RemoveRange(members);

        unitOfWork.Projects.Remove(project);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Project deleted");
    }

    // ------------------------------------------------------------ members

    public async Task<IReadOnlyList<ProjectMemberDto>> GetMembersAsync(Guid projectId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await FindProjectAsync(tenantId, projectId, ct);

        var members = await unitOfWork.Projects.Members.Query()
            .Where(m => m.TenantId == tenantId && m.ProjectId == projectId)
            .Include(m => m.Employee)
            .OrderBy(m => m.Role)
            .ToListAsync(ct);

        return members.Select(m => m.ToDto()).ToList();
    }

    public async Task<ProjectMemberDto> AddMemberAsync(
        Guid projectId, AddProjectMemberRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await FindProjectAsync(tenantId, projectId, ct);

        if (!await unitOfWork.Organization.ExistsAsync(
                e => e.Id == request.EmployeeId && e.TenantId == tenantId, ct))
            throw new NotFoundException("Employee not found");

        if (await unitOfWork.Projects.Members.ExistsAsync(
                m => m.TenantId == tenantId && m.ProjectId == projectId &&
                     m.EmployeeId == request.EmployeeId && m.EndDate == null, ct))
            throw new ConflictException("This employee is already a project member");

        var member = new ProjectMember
        {
            TenantId = tenantId,
            ProjectId = projectId,
            EmployeeId = request.EmployeeId,
            Role = string.IsNullOrWhiteSpace(request.Role) ? "Member" : request.Role.Trim(),
            AllocatedHours = request.AllocatedHours,
            StartDate = request.StartDate ?? clock.Today,
            EndDate = request.EndDate
        };

        await unitOfWork.Projects.Members.AddAsync(member, ct);
        await unitOfWork.SaveChangesAsync(ct);

        member.Employee = await unitOfWork.Organization.Query().FirstAsync(e => e.Id == member.EmployeeId, ct);
        return member.ToDto();
    }

    public async Task<ProjectMemberDto> UpdateMemberAsync(
        Guid projectId, Guid memberId, UpdateProjectMemberRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var member = await unitOfWork.Projects.Members.Query(false)
            .FirstOrDefaultAsync(m => m.Id == memberId && m.TenantId == tenantId && m.ProjectId == projectId, ct)
            ?? throw new NotFoundException("Project member not found");

        if (!string.IsNullOrWhiteSpace(request.Role))
            member.Role = request.Role.Trim();

        if (request.AllocatedHours is { } hours)
            member.AllocatedHours = hours;

        member.EndDate = request.EndDate;
        member.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);

        member.Employee = await unitOfWork.Organization.Query().FirstAsync(e => e.Id == member.EmployeeId, ct);
        return member.ToDto();
    }

    public async Task<OperationResult> RemoveMemberAsync(Guid projectId, Guid memberId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var member = await unitOfWork.Projects.Members.Query(false)
            .FirstOrDefaultAsync(m => m.Id == memberId && m.TenantId == tenantId && m.ProjectId == projectId, ct)
            ?? throw new NotFoundException("Project member not found");

        unitOfWork.Projects.Members.Remove(member);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Project member removed");
    }

    // ------------------------------------------------------------ tasks

    public async Task<PagedResult<TaskDto>> GetTasksAsync(Guid? projectId, PageQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var tasks = unitOfWork.Projects.Tasks.Query()
            .Where(t => t.TenantId == tenantId)
            .Include(t => t.Project)
            .AsQueryable();

        if (projectId is { } filterProjectId)
            tasks = tasks.Where(t => t.ProjectId == filterProjectId);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            tasks = tasks.Where(t => t.Title.ToLower().Contains(term));
        }

        var paged = await tasks
            .OrderByDescending(t => t.CreatedAt)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        var names = await EmployeeNamesAsync(
            paged.Items.Where(t => t.AssignedToEmployeeId.HasValue).Select(t => t.AssignedToEmployeeId!.Value), ct);

        return new PagedResult<TaskDto>(
            paged.Items.Select(t => MapTask(t, names)).ToList(),
            paged.Page, paged.PageSize, paged.TotalCount);
    }

    public async Task<TaskDto> GetTaskAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var task = await unitOfWork.Projects.Tasks.Query()
            .Where(t => t.Id == id && t.TenantId == tenantId)
            .Include(t => t.Project)
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Task not found");

        var names = await EmployeeNamesAsync(
            task.AssignedToEmployeeId is { } assignee ? [assignee] : [], ct);

        return MapTask(task, names);
    }

    public async Task<TaskDto> CreateTaskAsync(Guid projectId, CreateTaskRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await FindProjectAsync(tenantId, projectId, ct);

        if (request.ParentTaskId is { } parentId &&
            !await unitOfWork.Projects.Tasks.ExistsAsync(t => t.Id == parentId && t.ProjectId == projectId, ct))
            throw new NotFoundException("Parent task not found");

        await EnsureManagerAsync(tenantId, request.AssignedToEmployeeId, ct);

        var task = new TaskItem
        {
            TenantId = tenantId,
            ProjectId = projectId,
            ParentTaskId = request.ParentTaskId,
            Title = request.Title.Trim(),
            Description = request.Description,
            Status = request.Status,
            Priority = request.Priority,
            EstimatedHours = request.EstimatedHours,
            AssignedToEmployeeId = request.AssignedToEmployeeId,
            DueDate = request.DueDate,
            CompletedAt = request.Status == TaskItemStatus.Done ? clock.UtcNow : null
        };

        await unitOfWork.Projects.Tasks.AddAsync(task, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return await GetTaskAsync(task.Id, ct);
    }

    public async Task<TaskDto> UpdateTaskAsync(Guid id, UpdateTaskRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var task = await FindTaskAsync(tenantId, id, ct);

        await EnsureManagerAsync(tenantId, request.AssignedToEmployeeId, ct);

        task.Title = request.Title.Trim();
        task.Description = request.Description;
        task.Priority = request.Priority;
        task.EstimatedHours = request.EstimatedHours;
        task.ActualHours = request.ActualHours;
        task.AssignedToEmployeeId = request.AssignedToEmployeeId;
        task.DueDate = request.DueDate;
        task.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await GetTaskAsync(id, ct);
    }

    public async Task<TaskDto> UpdateTaskStatusAsync(Guid id, UpdateTaskStatusRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var task = await FindTaskAsync(tenantId, id, ct);

        task.Status = request.Status;
        task.CompletedAt = request.Status == TaskItemStatus.Done ? clock.UtcNow : null;
        task.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await GetTaskAsync(id, ct);
    }

    public async Task<OperationResult> DeleteTaskAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var task = await FindTaskAsync(tenantId, id, ct);

        if (await unitOfWork.Projects.Tasks.ExistsAsync(t => t.ParentTaskId == id, ct))
            throw new BusinessRuleException("Delete child tasks first");

        unitOfWork.Projects.Tasks.Remove(task);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Task deleted");
    }

    // ------------------------------------------------------------ time logs

    public async Task<IReadOnlyList<TimeLogDto>> GetTimeLogsAsync(Guid projectId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await FindProjectAsync(tenantId, projectId, ct);

        var logs = await unitOfWork.Projects.TimeLogs.Query()
            .Where(l => l.TenantId == tenantId && l.ProjectId == projectId)
            .Include(l => l.Employee)
            .OrderByDescending(l => l.Date)
            .ToListAsync(ct);

        return logs.Select(l => l.ToDto()).ToList();
    }

    public async Task<TimeLogDto> AddTimeLogAsync(
        Guid projectId, CreateTimeLogRequest request, Guid? employeeId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await FindProjectAsync(tenantId, projectId, ct);

        var resolvedEmployeeId = await unitOfWork.ResolveEmployeeAsync(currentUser, employeeId, ct);

        if (request.Hours <= 0)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["hours"] = ["Hours must be greater than zero"]
            });

        if (request.TaskId is { } taskId &&
            !await unitOfWork.Projects.Tasks.ExistsAsync(t => t.Id == taskId && t.ProjectId == projectId, ct))
            throw new NotFoundException("Task not found in this project");

        var log = new TimeLog
        {
            TenantId = tenantId,
            ProjectId = projectId,
            TaskId = request.TaskId,
            EmployeeId = resolvedEmployeeId,
            Date = request.Date,
            Hours = request.Hours,
            Billable = request.Billable,
            Description = request.Description
        };

        await unitOfWork.Projects.TimeLogs.AddAsync(log, ct);

        if (request.TaskId is { } linkedTaskId)
        {
            var task = await unitOfWork.Projects.Tasks.Query(false)
                .FirstOrDefaultAsync(t => t.Id == linkedTaskId, ct);

            if (task is not null)
            {
                task.ActualHours += request.Hours;
                task.UpdatedAt = clock.UtcNow;
            }
        }

        await unitOfWork.SaveChangesAsync(ct);

        log.Employee = await unitOfWork.Organization.Query().FirstAsync(e => e.Id == resolvedEmployeeId, ct);
        return log.ToDto();
    }

    // ------------------------------------------------------------ budget adjustments

    public async Task<IReadOnlyList<BudgetAdjustmentDto>> GetBudgetAdjustmentsAsync(Guid projectId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await FindProjectAsync(tenantId, projectId, ct);

        var adjustments = await unitOfWork.Projects.BudgetAdjustments.Query()
            .Where(b => b.TenantId == tenantId && b.ProjectId == projectId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(ct);

        var names = await EmployeeNamesAsync(adjustments.Select(b => b.RequestedByEmployeeId), ct);

        return adjustments
            .Select(b => b.ToDto(names.GetValueOrDefault(b.RequestedByEmployeeId) ?? string.Empty))
            .ToList();
    }

    public async Task<BudgetAdjustmentDto> CreateBudgetAdjustmentAsync(
        Guid projectId, CreateBudgetAdjustmentRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await FindProjectAsync(tenantId, projectId, ct);

        var requesterId = await unitOfWork.ResolveEmployeeAsync(currentUser, null, ct);

        var adjustment = new ProjectBudgetAdjustment
        {
            TenantId = tenantId,
            ProjectId = projectId,
            Title = request.Title.Trim(),
            Description = request.Description,
            RequestedByEmployeeId = requesterId,
            HoursDelta = request.HoursDelta,
            AmountDelta = request.AmountDelta,
            Status = RequestDecision.Pending
        };

        await unitOfWork.Projects.BudgetAdjustments.AddAsync(adjustment, ct);
        await unitOfWork.SaveChangesAsync(ct);

        var name = await EmployeeNameAsync(requesterId, ct);
        return adjustment.ToDto(name);
    }

    public async Task<BudgetAdjustmentDto> ReviewBudgetAdjustmentAsync(
        Guid id, ReviewBudgetAdjustmentRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var adjustment = await unitOfWork.Projects.BudgetAdjustments.Query(false)
            .FirstOrDefaultAsync(b => b.Id == id && b.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Budget adjustment not found");

        if (adjustment.Status != RequestDecision.Pending)
            throw new BusinessRuleException("This adjustment has already been reviewed");

        var decision = (request.Decision ?? string.Empty).Trim().ToLowerInvariant();
        if (decision is not ("approve" or "approved" or "reject" or "rejected"))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["decision"] = ["Decision must be 'approve' or 'reject'"]
            });

        var approved = decision.StartsWith("approve");
        adjustment.Status = approved ? RequestDecision.Approved : RequestDecision.Rejected;
        adjustment.Comments = request.Comments;
        adjustment.UpdatedAt = clock.UtcNow;

        if (approved)
        {
            var project = await unitOfWork.Projects.Query(false)
                .FirstOrDefaultAsync(p => p.Id == adjustment.ProjectId, ct);

            if (project is not null)
            {
                project.BudgetedHours += adjustment.HoursDelta;
                project.BudgetAmount = (project.BudgetAmount ?? 0) + adjustment.AmountDelta;
                project.UpdatedAt = clock.UtcNow;
            }

            adjustment.ApprovedAt = clock.UtcNow;
            adjustment.ApprovedByEmployeeId = await unitOfWork.ResolveEmployeeAsync(currentUser, null, ct);
        }

        await unitOfWork.SaveChangesAsync(ct);

        var name = await EmployeeNameAsync(adjustment.RequestedByEmployeeId, ct);
        return adjustment.ToDto(name);
    }

    // ------------------------------------------------------------ milestones

    public async Task<IReadOnlyList<ProjectMilestoneDto>> GetMilestonesAsync(Guid projectId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await FindProjectAsync(tenantId, projectId, ct);
        var milestones = await unitOfWork.Projects.Milestones.Query()
            .Where(m => m.TenantId == tenantId && m.ProjectId == projectId)
            .OrderBy(m => m.DueDate)
            .ToListAsync(ct);
        return milestones.Select(m => m.ToDto()).ToList();
    }

    public async Task<ProjectMilestoneDto> CreateMilestoneAsync(
        Guid projectId, CreateProjectMilestoneRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await FindProjectAsync(tenantId, projectId, ct);
        var milestone = new ProjectMilestone
        {
            TenantId = tenantId,
            ProjectId = projectId,
            Name = request.Name.Trim(),
            Description = request.Description,
            DueDate = request.DueDate
        };
        await unitOfWork.Projects.Milestones.AddAsync(milestone, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return milestone.ToDto();
    }

    public async Task<ProjectMilestoneDto> CompleteMilestoneAsync(Guid milestoneId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var milestone = await unitOfWork.Projects.Milestones.Query(false)
            .FirstOrDefaultAsync(m => m.Id == milestoneId && m.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Milestone not found");
        milestone.IsCompleted = true;
        milestone.CompletedAt = clock.UtcNow;
        milestone.UpdatedAt = clock.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
        return milestone.ToDto();
    }

    // ------------------------------------------------------------ updates

    public async Task<IReadOnlyList<ProjectUpdateDto>> GetUpdatesAsync(Guid projectId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await FindProjectAsync(tenantId, projectId, ct);
        var updates = await unitOfWork.Projects.Updates.Query()
            .Where(u => u.TenantId == tenantId && u.ProjectId == projectId)
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync(ct);
        return updates.Select(u => u.ToDto()).ToList();
    }

    public async Task<ProjectUpdateDto> CreateUpdateAsync(
        Guid projectId, CreateProjectUpdateRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await FindProjectAsync(tenantId, projectId, ct);
        var update = new ProjectUpdate
        {
            TenantId = tenantId,
            ProjectId = projectId,
            Title = request.Title.Trim(),
            Body = request.Body.Trim(),
            Category = request.Category,
            CompletedWork = request.CompletedWork,
            WorkInProgress = request.WorkInProgress,
            UpcomingWork = request.UpcomingWork,
            Risks = request.Risks,
            AuthorUserId = currentUser.UserId ?? Guid.Empty,
            Visibility = ProjectUpdateVisibility.Draft
        };
        await unitOfWork.Projects.Updates.AddAsync(update, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return update.ToDto();
    }

    public async Task<ProjectUpdateDto> PublishUpdateAsync(Guid updateId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var update = await unitOfWork.Projects.Updates.Query(false)
            .FirstOrDefaultAsync(u => u.Id == updateId && u.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Project update not found");
        update.Visibility = ProjectUpdateVisibility.Published;
        update.PublishedAt = clock.UtcNow;
        update.UpdatedAt = clock.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
        return update.ToDto();
    }

    // ------------------------------------------------------------ requirements and feedback

    public async Task<IReadOnlyList<ClientRequirementDto>> GetRequirementsAsync(Guid projectId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await FindProjectAsync(tenantId, projectId, ct);
        var items = await unitOfWork.Projects.Requirements.Query()
            .Where(r => r.TenantId == tenantId && r.ProjectId == projectId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(ct);
        return items.Select(r => r.ToDto()).ToList();
    }

    public async Task<ClientRequirementDto> CreateRequirementAsync(
        Guid projectId, CreateClientRequirementRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var project = await FindProjectAsync(tenantId, projectId, ct);
        if (!project.CustomerId.HasValue)
            throw new BusinessRuleException("A project customer is required for client requirements");
        var item = new ClientRequirement
        {
            TenantId = tenantId,
            ProjectId = projectId,
            CustomerId = project.CustomerId.Value,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            RequestType = request.RequestType.Trim(),
            Priority = request.Priority,
            DesiredDate = request.DesiredDate,
            Status = ClientRequirementStatus.Submitted
        };
        await unitOfWork.Projects.Requirements.AddAsync(item, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return item.ToDto();
    }

    public async Task<ClientRequirementDto> EstimateRequirementAsync(
        Guid requirementId, EstimateClientRequirementRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var item = await unitOfWork.Projects.Requirements.Query(false)
            .FirstOrDefaultAsync(r => r.Id == requirementId && r.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Requirement not found");
        item.EstimatedHours = request.EstimatedHours;
        item.EstimatedValue = request.EstimatedValue;
        item.InternalDecision = request.InternalDecision;
        item.Status = ClientRequirementStatus.Estimated;
        item.UpdatedAt = clock.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
        return item.ToDto();
    }

    public async Task<ClientRequirementDto> ReviewRequirementAsync(
        Guid requirementId, ReviewClientRequirementRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var item = await unitOfWork.Projects.Requirements.Query(false)
            .FirstOrDefaultAsync(r => r.Id == requirementId && r.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Requirement not found");
        var decision = request.Decision.Trim().ToLowerInvariant();
        item.Status = decision == "approve" ? ClientRequirementStatus.Approved
            : decision == "reject" ? ClientRequirementStatus.Rejected
            : decision == "clarify" ? ClientRequirementStatus.NeedMoreInformation
            : throw new AppValidationException(new Dictionary<string, string[]> {
                ["decision"] = ["Decision must be approve, reject or clarify"]
            });
        item.ClientReason = request.Reason;
        item.UpdatedAt = clock.UtcNow;
        if (item.Status == ClientRequirementStatus.Approved)
        {
            var project = await unitOfWork.Projects.Query(false)
                .FirstAsync(p => p.Id == item.ProjectId && p.TenantId == tenantId, ct);
            project.BudgetedHours += item.EstimatedHours;
            project.BudgetAmount = (project.BudgetAmount ?? 0) + item.EstimatedValue;
            project.UpdatedAt = clock.UtcNow;
        }
        await unitOfWork.SaveChangesAsync(ct);
        return item.ToDto();
    }

    public async Task<IReadOnlyList<ClientFeedbackDto>> GetFeedbackAsync(Guid projectId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await FindProjectAsync(tenantId, projectId, ct);
        var items = await unitOfWork.Projects.Feedback.Query()
            .Where(f => f.TenantId == tenantId && f.ProjectId == projectId)
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync(ct);
        return items.Select(f => f.ToDto()).ToList();
    }

    public async Task<ClientFeedbackDto> CreateFeedbackAsync(
        Guid projectId, CreateClientFeedbackRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var project = await FindProjectAsync(tenantId, projectId, ct);
        if (!project.CustomerId.HasValue)
            throw new BusinessRuleException("A project customer is required for client feedback");
        var item = new ClientFeedback
        {
            TenantId = tenantId,
            ProjectId = projectId,
            CustomerId = project.CustomerId.Value,
            Rating = request.Rating,
            Comment = request.Comment.Trim(),
            RelatedItem = request.RelatedItem,
            Status = "Submitted"
        };
        await unitOfWork.Projects.Feedback.AddAsync(item, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return item.ToDto();
    }

    public async Task<ClientFeedbackDto> ReplyFeedbackAsync(
        Guid feedbackId, ReplyClientFeedbackRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var item = await unitOfWork.Projects.Feedback.Query(false)
            .FirstOrDefaultAsync(f => f.Id == feedbackId && f.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Feedback not found");
        item.InternalResponse = request.Response.Trim();
        item.ClientVisibleResponse = request.Response.Trim();
        item.Status = "Resolved";
        item.UpdatedAt = clock.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
        return item.ToDto();
    }

    // ------------------------------------------------------------ documents and approvals

    public async Task<IReadOnlyList<ProjectDocumentDto>> GetDocumentsAsync(Guid projectId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await FindProjectAsync(tenantId, projectId, ct);
        var items = await unitOfWork.Projects.Documents.Query()
            .Where(d => d.TenantId == tenantId && d.ProjectId == projectId)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(ct);
        return items.Select(d => d.ToDto()).ToList();
    }

    public async Task<ProjectDocumentDto> CreateDocumentAsync(
        Guid projectId, CreateProjectDocumentRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await FindProjectAsync(tenantId, projectId, ct);
        var item = new ProjectDocumentLink
        {
            TenantId = tenantId,
            ProjectId = projectId,
            Title = request.Title.Trim(),
            FileUrl = request.FileUrl,
            StorageKey = request.StorageKey,
            ClientVisible = request.ClientVisible
        };
        await unitOfWork.Projects.Documents.AddAsync(item, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return item.ToDto();
    }

    public async Task<TimeLogDto> ReviewTimeLogAsync(
        Guid timeLogId, ReviewTimeLogRequest request, bool clientReview, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var log = await unitOfWork.Projects.TimeLogs.Query(false)
            .FirstOrDefaultAsync(l => l.Id == timeLogId && l.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Time log not found");
        var decision = request.Decision.Trim().ToLowerInvariant();
        if (decision is not ("approve" or "reject" or "clarify"))
            throw new AppValidationException(new Dictionary<string, string[]> {
                ["decision"] = ["Decision must be approve, reject or clarify"]
            });
        if (!clientReview)
        {
            log.InternalApprovalStatus = decision == "approve" ? ApprovalState.InternallyApproved
                : decision == "reject" ? ApprovalState.InternallyRejected
                : ApprovalState.PendingInternal;
            log.InternalApproverUserId = currentUser.UserId;
            log.InternalApprovedAt = clock.UtcNow;
        }
        else
        {
            if (log.InternalApprovalStatus != ApprovalState.InternallyApproved)
                throw new BusinessRuleException("Time must be internally approved before client review");
            log.ClientApprovalStatus = decision == "approve" ? ApprovalState.ClientApproved
                : decision == "reject" ? ApprovalState.ClientRejected
                : ApprovalState.ClarificationRequested;
            log.ClientApproverUserId = currentUser.UserId;
            log.ClientApprovedAt = clock.UtcNow;
        }
        log.ApprovalReason = request.Reason;
        log.UpdatedAt = clock.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
        log.Employee = await unitOfWork.Organization.Query().FirstAsync(e => e.Id == log.EmployeeId, ct);
        return log.ToDto();
    }

    public async Task<ProjectSummaryDto> GetSummaryAsync(Guid projectId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var project = await FindProjectAsync(tenantId, projectId, ct);
        var tasks = await unitOfWork.Projects.Tasks.Query()
            .Where(t => t.TenantId == tenantId && t.ProjectId == projectId).ToListAsync(ct);
        var logs = await unitOfWork.Projects.TimeLogs.Query()
            .Where(l => l.TenantId == tenantId && l.ProjectId == projectId).ToListAsync(ct);
        var allocated = tasks.Sum(t => t.EstimatedHours);
        var submitted = logs.Sum(l => l.Hours);
        var internalApproved = logs.Where(l => l.InternalApprovalStatus == ApprovalState.InternallyApproved).Sum(l => l.Hours);
        var clientApproved = logs.Where(l => l.ClientApprovalStatus == ApprovalState.ClientApproved).Sum(l => l.Hours);
        var billable = logs.Where(l => l.Billable).Sum(l => l.Hours);
        var budgetValue = (project.HourlyRate ?? 0) * (decimal)project.BudgetedHours;
        var labourCost = (decimal)internalApproved * 0m;
        return new ProjectSummaryDto(projectId, project.BudgetedHours, allocated, submitted,
            internalApproved, clientApproved, billable,
            Math.Max(0, project.BudgetedHours - submitted), budgetValue, labourCost,
            project.ProgressPercent, project.ProgressMethod);
    }

    // ------------------------------------------------------------ board

    public async Task<ProjectBoardDto> GetBoardAsync(Guid projectId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var project = await FindProjectAsync(tenantId, projectId, ct);

        var tasks = await unitOfWork.Projects.Tasks.Query()
            .Where(t => t.TenantId == tenantId && t.ProjectId == projectId)
            .Include(t => t.Project)
            .OrderBy(t => t.Priority)
            .ToListAsync(ct);

        var names = await EmployeeNamesAsync(
            tasks.Where(t => t.AssignedToEmployeeId.HasValue).Select(t => t.AssignedToEmployeeId!.Value), ct);

        var columns = Enum.GetValues<TaskItemStatus>()
            .Select(status => new TaskColumnDto(
                status.ToString(),
                tasks.Where(t => t.Status == status).Select(t => MapTask(t, names)).ToList()))
            .ToList();

        return new ProjectBoardDto(project.Id, project.Name, columns);
    }

    // ------------------------------------------------------------ helpers

    private static TaskDto MapTask(TaskItem task, IReadOnlyDictionary<Guid, string> names)
    {
        var dto = task.ToDto();
        return task.AssignedToEmployeeId is { } assignee
            ? dto with { AssigneeName = names.GetValueOrDefault(assignee) }
            : dto;
    }

    private async Task<ProjectDto> MapProjectAsync(Guid tenantId, Project project, CancellationToken ct)
    {
        var stats = await ProjectStatsAsync(tenantId, [project.Id], ct);
        var stat = stats.GetValueOrDefault(project.Id);
        var dto = project.ToDto(stat.Members, stat.Tasks, stat.Completed);

        return project.ManagerEmployeeId is { } managerId
            ? dto with { ManagerName = await EmployeeNameAsync(managerId, ct) }
            : dto;
    }

    private async Task<Dictionary<Guid, ProjectStat>> ProjectStatsAsync(
        Guid tenantId, IEnumerable<Guid> projectIds, CancellationToken ct)
    {
        var distinct = projectIds.Distinct().ToList();
        if (distinct.Count == 0)
            return [];

        var members = await unitOfWork.Projects.Members.Query()
            .Where(m => m.TenantId == tenantId && distinct.Contains(m.ProjectId))
            .GroupBy(m => m.ProjectId)
            .Select(g => new { ProjectId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.ProjectId, x => x.Count, ct);

        var tasks = await unitOfWork.Projects.Tasks.Query()
            .Where(t => t.TenantId == tenantId && distinct.Contains(t.ProjectId))
            .GroupBy(t => t.ProjectId)
            .Select(g => new
            {
                ProjectId = g.Key,
                Count = g.Count(),
                Completed = g.Count(t => t.Status == TaskItemStatus.Done)
            })
            .ToDictionaryAsync(x => x.ProjectId, x => new ProjectStat(0, x.Count, x.Completed), ct);

        return distinct.ToDictionary(
            id => id,
            id => new ProjectStat(
                members.GetValueOrDefault(id),
                tasks.GetValueOrDefault(id).Tasks,
                tasks.GetValueOrDefault(id).Completed));
    }

    private async Task<Project> FindProjectAsync(Guid tenantId, Guid id, CancellationToken ct, bool tracked = false)
    {
        var query = tracked ? unitOfWork.Projects.Query(false) : unitOfWork.Projects.Query();

        return await query.FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Project not found");
    }

    private async Task<TaskItem> FindTaskAsync(Guid tenantId, Guid id, CancellationToken ct) =>
        await unitOfWork.Projects.Tasks.Query(false)
            .FirstOrDefaultAsync(t => t.Id == id && t.TenantId == tenantId, ct)
        ?? throw new NotFoundException("Task not found");

    private async Task<Dictionary<Guid, string>> EmployeeNamesAsync(IEnumerable<Guid> ids, CancellationToken ct)
    {
        var distinct = ids.Distinct().ToList();
        if (distinct.Count == 0)
            return [];

        return await unitOfWork.Organization.Query()
            .Where(e => distinct.Contains(e.Id))
            .Select(e => new { e.Id, e.FirstName, e.LastName })
            .ToDictionaryAsync(e => e.Id, e => (e.FirstName + " " + e.LastName).Trim(), ct);
    }

    private async Task<string> EmployeeNameAsync(Guid employeeId, CancellationToken ct)
    {
        var names = await EmployeeNamesAsync([employeeId], ct);
        return names.GetValueOrDefault(employeeId) ?? string.Empty;
    }

    private async Task EnsureManagerAsync(Guid tenantId, Guid? employeeId, CancellationToken ct)
    {
        if (employeeId is not { } id)
            return;

        if (!await unitOfWork.Organization.ExistsAsync(e => e.Id == id && e.TenantId == tenantId, ct))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["employeeId"] = ["Employee was not found in this workspace"]
            });
    }

    private readonly record struct ProjectStat(int Members, int Tasks, int Completed);
}
