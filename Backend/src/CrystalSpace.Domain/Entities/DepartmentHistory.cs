using CrystalSpace.Domain.Common;

namespace CrystalSpace.Domain.Entities;

/// <summary>
/// Append-only audit trail for department operations: creation, edits, status
/// changes, leadership, hierarchy moves, employee assignment and archival.
/// </summary>
public class DepartmentHistory : TenantEntity
{
    public Guid DepartmentId { get; set; }
    public Department? Department { get; set; }

    public string Action { get; set; } = string.Empty;

    /// <summary>Logical area the change belongs to, e.g. <c>Hierarchy</c> or <c>Leadership</c>.</summary>
    public string Entity { get; set; } = "Department";

    public Guid? EntityId { get; set; }
    public string? Details { get; set; }
    public string? PreviousValue { get; set; }
    public string? NewValue { get; set; }
    public string PerformedBy { get; set; } = string.Empty;
    public Guid? PerformedByUserId { get; set; }
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// One employee move between departments. The employee record keeps a single
/// primary department; this table is the history of how it got there.
/// </summary>
public class DepartmentTransfer : TenantEntity
{
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public Guid? FromDepartmentId { get; set; }
    public Guid ToDepartmentId { get; set; }
    public Department? ToDepartment { get; set; }

    public Guid? ManagerEmployeeId { get; set; }
    public DateOnly EffectiveDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public string? Reason { get; set; }
    public string PerformedBy { get; set; } = string.Empty;
    public Guid? PerformedByUserId { get; set; }
}
