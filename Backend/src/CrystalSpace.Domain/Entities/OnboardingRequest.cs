using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class OnboardingRequest : BaseEntity
{
    public string CompanyName { get; set; } = string.Empty;
    public string? Slug { get; set; }
    public string OwnerName { get; set; } = string.Empty;
    public string OwnerEmail { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public int EmployeeCount { get; set; }
    public Guid? PlanId { get; set; }
    public string? Message { get; set; }
    public OnboardingStatus Status { get; set; } = OnboardingStatus.Pending;
    public string? Notes { get; set; }
    public Guid? TenantId { get; set; }
}
