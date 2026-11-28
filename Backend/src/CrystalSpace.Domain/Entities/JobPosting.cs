using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class JobPosting : TenantEntity
{
    public Guid RequisitionId { get; set; }
    public JobRequisition? Requisition { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Requirements { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public EmploymentType EmploymentType { get; set; } = EmploymentType.FullTime;
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }
    public string Currency { get; set; } = "USD";
    public JobPostingStatus Status { get; set; } = JobPostingStatus.Draft;
    public DateTime? PublishedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public int Openings { get; set; } = 1;
    public Guid? HiringManagerEmployeeId { get; set; }
    public Guid? DepartmentId { get; set; }
}
