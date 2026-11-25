using CrystalWorkspace.Domain.Enums;

namespace CrystalWorkspace.Domain.Entities;

/// <summary>
/// Demo or trial onboarding request submitted from the public landing site.
/// </summary>
public class OnboardingRequest : BaseEntity
{
    public string CompanyName { get; set; } = string.Empty;
    public string ContactName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public int? EmployeeCount { get; set; }
    public string? Message { get; set; }
    public string? RequestedPlanSlug { get; set; }
    public OnboardingStatus Status { get; set; } = OnboardingStatus.Pending;
}
