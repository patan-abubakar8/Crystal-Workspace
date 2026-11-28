using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class JobApplication : TenantEntity
{
    public Guid JobPostingId { get; set; }
    public JobPosting? JobPosting { get; set; }
    public Guid CandidateId { get; set; }
    public Candidate? Candidate { get; set; }
    public ApplicationStage Stage { get; set; } = ApplicationStage.Applied;
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    public string? CoverLetter { get; set; }
    public double? Score { get; set; }
    public string? RejectionReason { get; set; }
    public Guid? OwnerEmployeeId { get; set; }
}
