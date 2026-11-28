using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class LeavePolicy : TenantEntity
{
    public string Name { get; set; } = string.Empty;
    public Guid LeaveTypeId { get; set; }
    public LeaveType? LeaveType { get; set; }
    public double AnnualEntitlement { get; set; }
    public AccrualFrequency AccrualFrequency { get; set; } = AccrualFrequency.Yearly;
    public double MaxCarryForwardDays { get; set; }
    public Guid? DepartmentId { get; set; }
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
}
