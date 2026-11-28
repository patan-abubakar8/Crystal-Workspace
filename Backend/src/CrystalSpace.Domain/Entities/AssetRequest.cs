using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class AssetRequest : TenantEntity
{
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public Guid AssetCategoryId { get; set; }
    public AssetCategory? AssetCategory { get; set; }
    public Guid? AssetId { get; set; }
    public string Justification { get; set; } = string.Empty;
    public AssetRequestStatus Status { get; set; } = AssetRequestStatus.Pending;
    public Guid? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewComment { get; set; }
    public Guid? FulfilledAssetId { get; set; }
}
