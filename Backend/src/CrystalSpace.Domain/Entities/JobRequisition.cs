using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class JobRequisition : TenantEntity
{
    public string Title { get; set; } = string.Empty;
    public Guid DepartmentId { get; set; }
    public Guid? DesignationId { get; set; }
    public int Headcount { get; set; } = 1;
    public EmploymentType EmploymentType { get; set; } = EmploymentType.FullTime;
    public Priority Priority { get; set; } = Priority.Medium;
    public RequisitionStatus Status { get; set; } = RequisitionStatus.Draft;
    public string? Justification { get; set; }
    public Guid RequestedByUserId { get; set; }
    public Guid? ApprovedByUserId { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateOnly? TargetDate { get; set; }
}
