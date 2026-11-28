using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class LeaveBalance : TenantEntity
{
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public Guid LeaveTypeId { get; set; }
    public LeaveType? LeaveType { get; set; }
    public int Year { get; set; } = DateTime.UtcNow.Year;
    public double EntitledDays { get; set; }
    public double UsedDays { get; set; }
    public double CarriedForwardDays { get; set; }
    public double AdjustedDays { get; set; }

    public double AvailableDays => EntitledDays + CarriedForwardDays + AdjustedDays - UsedDays;
}
