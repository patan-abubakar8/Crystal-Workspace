using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class LeaveType : TenantEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public bool IsPaid { get; set; } = true;
    public bool RequiresApproval { get; set; } = true;
    public int? MaxDaysPerRequest { get; set; }
    public bool CarryForward { get; set; }
    public string Color { get; set; } = "#4A90E2";
    public bool IsActive { get; set; } = true;
}
