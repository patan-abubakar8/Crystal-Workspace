using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class ExpenseCategory : TenantEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public bool RequiresReceipt { get; set; } = true;
    public decimal? MaxAmountPerClaim { get; set; }
    public bool IsActive { get; set; } = true;
}
