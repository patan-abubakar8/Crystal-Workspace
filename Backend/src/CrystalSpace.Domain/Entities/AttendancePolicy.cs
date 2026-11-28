using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class AttendancePolicy : TenantEntity
{
    public string Name { get; set; } = string.Empty;
    public Guid? DepartmentId { get; set; }
    public TimeOnly WorkStartTime { get; set; } = new(9, 0);
    public TimeOnly WorkEndTime { get; set; } = new(18, 0);
    public int GraceMinutes { get; set; } = 15;
    public double MinimumHours { get; set; } = 8;
    public double HalfDayHours { get; set; } = 4;
    public string WeekendDays { get; set; } = "Saturday,Sunday";
    public bool AllowRemote { get; set; } = true;
    public bool IpRestricted { get; set; }
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
}
