using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class InterviewFeedback : TenantEntity
{
    public Guid InterviewId { get; set; }
    public Interview? Interview { get; set; }
    public Guid InterviewerEmployeeId { get; set; }
    public int Rating { get; set; }
    public string? Strengths { get; set; }
    public string? Weaknesses { get; set; }
    public InterviewRecommendation Recommendation { get; set; } = InterviewRecommendation.Hold;
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
}
