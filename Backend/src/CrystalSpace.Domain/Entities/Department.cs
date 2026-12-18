using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

/// <summary>
/// Organizational unit. Departments carry the reporting hierarchy, leadership and
/// operational identity; employees remain the single identity every other module
/// references through <c>Employee.DepartmentId</c>. Departments are archived, never
/// hard-deleted once they hold employees or history.
/// </summary>
public class Department : TenantEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }

    /// <summary>Business grouping such as Engineering, Operations or Support.</summary>
    public string? Category { get; set; }
    public string? LogoUrl { get; set; }

    public DepartmentStatus Status { get; set; } = DepartmentStatus.Active;

    public Guid? ParentDepartmentId { get; set; }
    public Department? Parent { get; set; }

    /// <summary>Department head. References an existing employee; no employee data is copied.</summary>
    public Guid? ManagerEmployeeId { get; set; }
    public Guid? AssistantManagerEmployeeId { get; set; }
    public Guid? AdministratorEmployeeId { get; set; }

    /// <summary>Manager this department reports to, when it differs from its head.</summary>
    public Guid? ReportingManagerEmployeeId { get; set; }

    public string? Location { get; set; }
    public string? OfficeLocation { get; set; }
    public string? CostCenterCode { get; set; }
    public string? Email { get; set; }
    public string? ContactNumber { get; set; }

    /// <summary>Date the current structure took effect.</summary>
    public DateOnly? EffectiveFrom { get; set; }

    /// <summary>Derived flag kept in sync with <see cref="Status"/> for existing queries.</summary>
    public bool IsActive { get; set; } = true;

    public DateTime? ArchivedAt { get; set; }
    public Guid? ArchivedByUserId { get; set; }
    public string? ArchiveReason { get; set; }
}
