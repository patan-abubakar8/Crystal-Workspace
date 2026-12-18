using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

/// <summary>
/// Organisational unit. <c>Type</c> separates the concepts the platform stores in
/// one table; the team module works with <see cref="TeamType"/> units, which always
/// belong to a department. Employees reference their primary unit through
/// <c>Employee.TeamId</c> and roles/dates through <see cref="EmployeeAssignment"/>.
/// </summary>
public class OrganizationalUnit : TenantEntity
{
    public const string TeamType = "Team";

    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Type { get; set; } = TeamType;
    public Guid? ParentId { get; set; }

    /// <summary>Owning department. Required for teams created through the team module.</summary>
    public Guid? DepartmentId { get; set; }
    public Department? Department { get; set; }

    /// <summary>Team leader (head of the unit). References an existing employee.</summary>
    public Guid? HeadEmployeeId { get; set; }
    public Guid? AssistantHeadEmployeeId { get; set; }

    public string? Description { get; set; }
    public string? Category { get; set; }
    public string? Location { get; set; }
    public string? WorkMode { get; set; }

    public TeamStatus Status { get; set; } = TeamStatus.Active;

    public bool IsArchived { get; set; }
    public DateTime? ArchivedAt { get; set; }
    public string? ArchiveReason { get; set; }
}
