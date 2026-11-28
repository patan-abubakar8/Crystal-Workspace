using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class ProjectBudgetAdjustment : TenantEntity
{
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid RequestedByEmployeeId { get; set; }
    public double HoursDelta { get; set; }
    public decimal AmountDelta { get; set; }
    public RequestDecision Status { get; set; } = RequestDecision.Pending;
    public Guid? ApprovedByEmployeeId { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? Comments { get; set; }
}
