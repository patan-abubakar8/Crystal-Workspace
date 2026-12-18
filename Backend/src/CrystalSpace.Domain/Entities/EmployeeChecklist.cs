using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

/// <summary>
/// Onboarding or offboarding run for one employee. The checklist is the durable
/// record of the process: items, owners, due dates and sign-off survive status
/// changes and are never deleted when an employee is archived.
/// </summary>
public class EmployeeChecklist : TenantEntity
{
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public ChecklistKind Kind { get; set; } = ChecklistKind.Onboarding;
    public ChecklistStatus Status { get; set; } = ChecklistStatus.InProgress;

    /// <summary>Name of the template the items were generated from, when one was used.</summary>
    public string? TemplateName { get; set; }

    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public DateOnly? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public Guid? StartedByUserId { get; set; }
    public string? Notes { get; set; }

    public ICollection<EmployeeChecklistTask> Tasks { get; set; } = new List<EmployeeChecklistTask>();

    public bool IsOpen => Status == ChecklistStatus.InProgress;
}

public class EmployeeChecklistTask : TenantEntity
{
    public Guid ChecklistId { get; set; }
    public EmployeeChecklist? Checklist { get; set; }

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    /// <summary>Grouping shown in the UI, e.g. <c>Documents</c> or <c>IT</c>.</summary>
    public string Category { get; set; } = "General";

    public ChecklistOwner Owner { get; set; } = ChecklistOwner.Hr;
    public ChecklistItemStatus Status { get; set; } = ChecklistItemStatus.Pending;
    public int SortOrder { get; set; }
    public DateOnly? DueDate { get; set; }
    public bool IsRequired { get; set; } = true;
    public DateTime? CompletedAt { get; set; }
    public Guid? CompletedByUserId { get; set; }
    public string? CompletedBy { get; set; }
    public string? Notes { get; set; }
}
