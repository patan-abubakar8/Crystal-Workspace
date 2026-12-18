using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class TimeLog : TenantEntity
{
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }
    public Guid? TaskId { get; set; }
    public TaskItem? Task { get; set; }
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public double Hours { get; set; }
    public bool Billable { get; set; } = true;
    public string? Description { get; set; }
    public ApprovalState InternalApprovalStatus { get; set; } = ApprovalState.Submitted;
    public ApprovalState ClientApprovalStatus { get; set; } = ApprovalState.Draft;
    public DateTime? SubmittedAt { get; set; }
    public Guid? InternalApproverUserId { get; set; }
    public DateTime? InternalApprovedAt { get; set; }
    public Guid? ClientApproverUserId { get; set; }
    public DateTime? ClientApprovedAt { get; set; }
    public string? ApprovalReason { get; set; }
    public int RevisionVersion { get; set; } = 1;
}
