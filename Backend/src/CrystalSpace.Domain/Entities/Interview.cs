using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class Interview : TenantEntity
{
    public Guid ApplicationId { get; set; }
    public JobApplication? Application { get; set; }
    public int Round { get; set; } = 1;
    public string Type { get; set; } = "Technical";
    public DateTime ScheduledAt { get; set; }
    public int DurationMinutes { get; set; } = 45;
    public Guid InterviewerEmployeeId { get; set; }
    public InterviewMode Mode { get; set; } = InterviewMode.Video;
    public string? MeetingLink { get; set; }
    public InterviewStatus Status { get; set; } = InterviewStatus.Scheduled;
    public string? Notes { get; set; }
}
