using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class Asset : TenantEntity
{
    public string AssetTag { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public AssetCategory? Category { get; set; }
    public string? Manufacturer { get; set; }
    public string? Model { get; set; }
    public string? SerialNumber { get; set; }
    public DateOnly? PurchaseDate { get; set; }
    public decimal PurchaseCost { get; set; }
    public string Condition { get; set; } = "New";
    public AssetStatus Status { get; set; } = AssetStatus.Available;
    public Guid? AssignedToEmployeeId { get; set; }
    public DateTime? AssignedAt { get; set; }
    public string? Location { get; set; }
    public string? Notes { get; set; }
}
