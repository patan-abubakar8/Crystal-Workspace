namespace CrystalWorkspace.Domain.Entities;

/// <summary>
/// Subscription plan offered by Crystal Workspace.
/// </summary>
public class Plan : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public decimal PriceMonthly { get; set; }
    public decimal PriceYearly { get; set; }
    public int? MaxUsers { get; set; }
    public int MaxStorageGb { get; set; } = 10;
    public List<string> Features { get; set; } = [];
    public bool IsPopular { get; set; }
    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
    public string CtaText { get; set; } = "Get Started";
    public string AccentColor { get; set; } = "#10B981";

    public ICollection<Tenant> Tenants { get; set; } = [];
}
