using CrystalWorkspace.Domain.Enums;

namespace CrystalWorkspace.Domain.Entities;

/// <summary>
/// Represents an isolated tenant organization workspace.
/// </summary>
public class Tenant : BaseEntity
{
    public string CompanyName { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? CustomDomain { get; set; }
    public string DbName { get; set; } = string.Empty;
    public string DbHost { get; set; } = "localhost";
    public TenantStatus Status { get; set; } = TenantStatus.Trial;
    public Guid PlanId { get; set; }
    public Plan? Plan { get; set; }
    public DateTime? TrialEndsAt { get; set; }
    public string OwnerEmail { get; set; } = string.Empty;
    public string OwnerName { get; set; } = string.Empty;
    public int? MaxUsers { get; set; }
}
