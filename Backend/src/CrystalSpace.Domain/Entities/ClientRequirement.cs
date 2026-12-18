namespace CrystalSpace.Domain.Entities;

using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

public class ClientRequirement : TenantEntity
{
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }
    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string RequestType { get; set; } = "NewRequirement";
    public Priority Priority { get; set; } = Priority.Medium;
    public DateOnly? DesiredDate { get; set; }
    public ClientRequirementStatus Status { get; set; } = ClientRequirementStatus.Submitted;
    public double EstimatedHours { get; set; }
    public decimal EstimatedValue { get; set; }
    public string? InternalDecision { get; set; }
    public string? ClientReason { get; set; }
}
