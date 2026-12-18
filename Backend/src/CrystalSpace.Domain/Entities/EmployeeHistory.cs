using CrystalSpace.Domain.Common;

namespace CrystalSpace.Domain.Entities;

/// <summary>
/// Append-only audit trail for employee operations. Sensitive values (salary,
/// bank details, identity documents) are recorded as a masked summary in
/// <see cref="NewValue"/>, never as raw payloads.
/// </summary>
public class EmployeeHistory : TenantEntity
{
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public string Action { get; set; } = string.Empty;

    /// <summary>Logical area the change belongs to, e.g. <c>Employment</c> or <c>Document</c>.</summary>
    public string Entity { get; set; } = "Employee";

    /// <summary>Identifier of the affected child record, when the action targets one.</summary>
    public Guid? EntityId { get; set; }

    public string? Details { get; set; }
    public string? PreviousValue { get; set; }
    public string? NewValue { get; set; }
    public string PerformedBy { get; set; } = string.Empty;
    public Guid? PerformedByUserId { get; set; }
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}
