using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class Plan : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal PriceMonthly { get; set; }
    public decimal PriceYearly { get; set; }
    public int? MaxUsers { get; set; }
    public int MaxStorageGb { get; set; }
    public List<string> Features { get; set; } = new();
    public bool IsActive { get; set; } = true;
    public bool IsPopular { get; set; }
    public int DisplayOrder { get; set; }
    public string CtaText { get; set; } = "Get Started";
    public string AccentColor { get; set; } = "#10B981";
    public int TrialDays { get; set; } = 14;
}
