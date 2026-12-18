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
/// Owns onboarding and offboarding runs for an employee. Items are copied from a
/// template on start so a running process is never rewritten, and the checklist
/// itself is the audit-friendly record of who signed off what.
/// </summary>
public sealed class EmployeeChecklistService(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock,
    EmployeeAccessGuard access) : IEmployeeChecklistService
{
    // ------------------------------------------------------------ reads

    public async Task<IReadOnlyList<EmployeeChecklistDto>> GetAsync(Guid employeeId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeAsync(tenantId, employeeId, ct);
        await access.EnsureCanViewSensitiveAsync(employeeId, ct);

        var checklists = await QueryChecklists(tenantId)
            .Where(checklist => checklist.EmployeeId == employeeId)
            .OrderByDescending(checklist => checklist.CreatedAt)
            .ToListAsync(ct);

        return checklists.Select(ToDto).ToList();
    }

    // ------------------------------------------------------------ commands

    public async Task<EmployeeChecklistDto> StartAsync(
        Guid employeeId, StartEmployeeChecklistRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var employee = await EnsureEmployeeAsync(tenantId, employeeId, ct);
        await access.EnsureCanViewSensitiveAsync(employee, ct);

        if (await unitOfWork.Organization.Checklists.ExistsAsync(
                checklist => checklist.TenantId == tenantId &&
                             checklist.EmployeeId == employeeId &&
                             checklist.Kind == request.Kind &&
                             checklist.Status == ChecklistStatus.InProgress,
                ct))
            throw new ConflictException($"An open {request.Kind} checklist already exists for this employee");

        var start = request.StartDate ?? clock.Today;
        var due = request.DueDate ?? DefaultDueDate(request.Kind, employee, start);

        var templateName = request.Items is { Count: > 0 }
            ? Clean(request.TemplateName)
            : Clean(request.TemplateName) ?? DefaultTemplateName(request.Kind);

        var checklist = new EmployeeChecklist
        {
            TenantId = tenantId,
            EmployeeId = employeeId,
            Kind = request.Kind,
            Status = ChecklistStatus.InProgress,
            TemplateName = templateName,
            StartDate = start,
            DueDate = due,
            Notes = Clean(request.Notes),
            StartedByUserId = currentUser.UserId
        };

        if (request.Items is { Count: > 0 })
        {
            checklist.Tasks = request.Items
                .Select((item, index) => NewTask(tenantId, item, index))
                .ToList();
        }
        else
        {
            foreach (var template in ChecklistTemplates.Build(request.Kind, start, due))
            {
                template.TenantId = tenantId;
                checklist.Tasks.Add(template);
            }
        }

        await unitOfWork.Organization.Checklists.AddAsync(checklist, ct);
        await AddHistoryAsync(tenantId, employeeId, "ChecklistStarted", checklist.Id,
            $"{request.Kind} checklist started with {checklist.Tasks.Count} items", ct);
        await unitOfWork.SaveChangesAsync(ct);

        return ToDto(checklist);
    }

    public async Task<EmployeeChecklistDto> UpdateTaskAsync(
        Guid checklistId, Guid taskId, UpdateChecklistTaskRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var checklist = await FindChecklistAsync(tenantId, checklistId, ct);
        await access.EnsureCanViewSensitiveAsync(checklist.EmployeeId, ct);

        var task = checklist.Tasks.FirstOrDefault(item => item.Id == taskId)
            ?? throw new NotFoundException("Checklist item not found");

        if (request.Title is not null)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                throw new AppValidationException(new Dictionary<string, string[]>
                {
                    ["title"] = ["Checklist item title is required"]
                });

            task.Title = request.Title.Trim();
        }

        if (request.Description is not null)
            task.Description = Clean(request.Description);

        if (request.Category is not null)
            task.Category = string.IsNullOrWhiteSpace(request.Category) ? "General" : request.Category.Trim();

        if (request.Owner is { } owner)
            task.Owner = owner;

        if (request.DueDate is { } dueDate)
            task.DueDate = dueDate;

        if (request.IsRequired is { } isRequired)
            task.IsRequired = isRequired;

        if (request.Notes is not null)
            task.Notes = Clean(request.Notes);

        if (request.Status is { } status)
        {
            ApplyStatus(task, status);
            await AddHistoryAsync(tenantId, checklist.EmployeeId, "ChecklistItemUpdated", checklist.Id,
                status is ChecklistItemStatus.Completed
                    ? $"'{task.Title}' completed"
                    : $"'{task.Title}' marked {SplitWords(status.ToString())}", ct);
        }

        task.UpdatedAt = clock.UtcNow;
        Recompute(checklist);

        await unitOfWork.SaveChangesAsync(ct);
        return ToDto(checklist);
    }

    public async Task<EmployeeChecklistDto> AddTaskAsync(
        Guid checklistId, AddChecklistTaskRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var checklist = await FindChecklistAsync(tenantId, checklistId, ct);
        await access.EnsureCanViewSensitiveAsync(checklist.EmployeeId, ct);

        if (string.IsNullOrWhiteSpace(request.Title))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["title"] = ["Checklist item title is required"]
            });

        var task = new EmployeeChecklistTask
        {
            TenantId = tenantId,
            ChecklistId = checklist.Id,
            Title = request.Title.Trim(),
            Description = Clean(request.Description),
            Category = string.IsNullOrWhiteSpace(request.Category) ? "General" : request.Category.Trim(),
            Owner = request.Owner,
            Status = ChecklistItemStatus.Pending,
            SortOrder = checklist.Tasks.Count == 0 ? 0 : checklist.Tasks.Max(item => item.SortOrder) + 1,
            DueDate = request.DueDate ?? checklist.DueDate,
            IsRequired = request.IsRequired,
            Notes = Clean(request.Notes)
        };

        checklist.Tasks.Add(task);
        checklist.Status = ChecklistStatus.InProgress;
        checklist.CompletedAt = null;
        checklist.UpdatedAt = clock.UtcNow;

        await AddHistoryAsync(tenantId, checklist.EmployeeId, "ChecklistItemAdded", checklist.Id,
            $"'{task.Title}' added to the {SplitWords(checklist.Kind.ToString())} checklist", ct);

        await unitOfWork.SaveChangesAsync(ct);
        return ToDto(checklist);
    }

    public async Task<EmployeeChecklistDto> RemoveTaskAsync(
        Guid checklistId, Guid taskId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var checklist = await FindChecklistAsync(tenantId, checklistId, ct);
        await access.EnsureCanViewSensitiveAsync(checklist.EmployeeId, ct);

        var task = checklist.Tasks.FirstOrDefault(item => item.Id == taskId)
            ?? throw new NotFoundException("Checklist item not found");

        checklist.Tasks.Remove(task);
        unitOfWork.Organization.ChecklistTasks.Remove(task);

        Recompute(checklist);
        checklist.UpdatedAt = clock.UtcNow;

        await AddHistoryAsync(tenantId, checklist.EmployeeId, "ChecklistItemRemoved", checklist.Id,
            $"'{task.Title}' removed from the checklist", ct);

        await unitOfWork.SaveChangesAsync(ct);
        return ToDto(checklist);
    }

    public async Task<OperationResult> DeleteAsync(Guid checklistId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var checklist = await FindChecklistAsync(tenantId, checklistId, ct);
        await access.EnsureCanViewSensitiveAsync(checklist.EmployeeId, ct);

        unitOfWork.Organization.ChecklistTasks.RemoveRange(checklist.Tasks);
        unitOfWork.Organization.Checklists.Remove(checklist);

        await AddHistoryAsync(tenantId, checklist.EmployeeId, "ChecklistDeleted", checklist.Id,
            $"{SplitWords(checklist.Kind.ToString())} checklist deleted", ct);

        await unitOfWork.SaveChangesAsync(ct);
        return OperationResult.Done("Checklist deleted");
    }

    // ------------------------------------------------------------ helpers

    private IQueryable<EmployeeChecklist> QueryChecklists(Guid tenantId) =>
        unitOfWork.Organization.Checklists.Query()
            .Where(checklist => checklist.TenantId == tenantId)
            .Include(checklist => checklist.Tasks);

    private async Task<EmployeeChecklist> FindChecklistAsync(Guid tenantId, Guid id, CancellationToken ct) =>
        await unitOfWork.Organization.Checklists.Query(false)
            .Where(checklist => checklist.Id == id && checklist.TenantId == tenantId)
            .Include(checklist => checklist.Tasks)
            .FirstOrDefaultAsync(ct)
        ?? throw new NotFoundException("Checklist not found");

    private async Task<Employee> EnsureEmployeeAsync(Guid tenantId, Guid employeeId, CancellationToken ct) =>
        await unitOfWork.Organization.Query()
            .FirstOrDefaultAsync(employee => employee.Id == employeeId && employee.TenantId == tenantId, ct)
        ?? throw new NotFoundException("Employee not found");

    private static EmployeeChecklistTask NewTask(
        Guid tenantId, ChecklistTemplateItemRequest item, int index) => new()
    {
        TenantId = tenantId,
        Title = item.Title.Trim(),
        Description = Clean(item.Description),
        Category = string.IsNullOrWhiteSpace(item.Category) ? "General" : item.Category.Trim(),
        Owner = item.Owner,
        Status = ChecklistItemStatus.Pending,
        SortOrder = index,
        DueDate = item.DueDate,
        IsRequired = item.IsRequired
    };

    private void ApplyStatus(EmployeeChecklistTask task, ChecklistItemStatus status)
    {
        task.Status = status;

        if (status is ChecklistItemStatus.Completed)
        {
            task.CompletedAt ??= clock.UtcNow;
            task.CompletedBy ??= currentUser.Email ?? "system";
            task.CompletedByUserId ??= currentUser.UserId;
        }
        else
        {
            task.CompletedAt = null;
            task.CompletedBy = null;
            task.CompletedByUserId = null;
        }
    }

    private void Recompute(EmployeeChecklist checklist)
    {
        var required = checklist.Tasks.Where(task => task.IsRequired).ToList();
        var done = required.Count > 0
            ? required.All(task => task.Status is ChecklistItemStatus.Completed or ChecklistItemStatus.Skipped)
            : checklist.Tasks.Count > 0 &&
              checklist.Tasks.All(task => task.Status is ChecklistItemStatus.Completed or ChecklistItemStatus.Skipped);

        if (checklist.Status == ChecklistStatus.Cancelled)
            return;

        if (done && checklist.Tasks.Count > 0)
        {
            checklist.Status = ChecklistStatus.Completed;
            checklist.CompletedAt ??= clock.UtcNow;
        }
        else
        {
            checklist.Status = ChecklistStatus.InProgress;
            checklist.CompletedAt = null;
        }
    }

    private DateOnly DefaultDueDate(ChecklistKind kind, Employee employee, DateOnly start)
    {
        if (kind == ChecklistKind.Offboarding && employee.LastWorkingDay is { } lastDay)
            return DateOnly.FromDateTime(lastDay);

        return start.AddDays(30);
    }

    private static string DefaultTemplateName(ChecklistKind kind) =>
        kind == ChecklistKind.Onboarding
            ? ChecklistTemplates.OnboardingTemplateName
            : ChecklistTemplates.OffboardingTemplateName;

    private async Task AddHistoryAsync(
        Guid tenantId, Guid employeeId, string action, Guid entityId, string details, CancellationToken ct) =>
        await unitOfWork.Organization.History.AddAsync(new EmployeeHistory
        {
            TenantId = tenantId,
            EmployeeId = employeeId,
            Action = action,
            Entity = "Checklist",
            EntityId = entityId,
            Details = details,
            PerformedBy = currentUser.Email ?? "system",
            PerformedByUserId = currentUser.UserId,
            OccurredAt = clock.UtcNow
        }, ct);

    private static EmployeeChecklistDto ToDto(EmployeeChecklist checklist)
    {
        var tasks = checklist.Tasks
            .OrderBy(task => task.SortOrder)
            .ThenBy(task => task.Title)
            .Select(task => new EmployeeChecklistTaskDto(
                task.Id, task.Title, task.Description, task.Category, task.Owner.ToString(),
                task.Status.ToString(), task.SortOrder, task.DueDate, task.IsRequired,
                task.CompletedAt, task.CompletedBy, task.Notes))
            .ToList();

        var required = tasks.Where(task => task.IsRequired).ToList();
        var completed = tasks.Count(task => task.Status is "Completed" or "Skipped");
        var requiredCompleted = required.Count(task => task.Status is "Completed" or "Skipped");

        var progress = required.Count > 0
            ? requiredCompleted * 100 / required.Count
            : tasks.Count == 0 ? 0 : completed * 100 / tasks.Count;

        return new EmployeeChecklistDto(
            checklist.Id, checklist.Kind.ToString(), checklist.Status.ToString(), checklist.TemplateName,
            checklist.StartDate, checklist.DueDate, checklist.CompletedAt, checklist.CreatedAt,
            tasks.Count, completed, required.Count, requiredCompleted, progress, tasks);
    }

    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string SplitWords(string value) =>
        System.Text.RegularExpressions.Regex.Replace(value, "([a-z])([A-Z])", "$1 $2");
}
