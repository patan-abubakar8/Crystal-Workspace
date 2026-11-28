using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class AttendanceRecord : TenantEntity
{
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public DateOnly Date { get; set; }
    public DateTime? ClockIn { get; set; }
    public DateTime? ClockOut { get; set; }
    public int TotalMinutes { get; set; }
    public AttendanceStatus Status { get; set; } = AttendanceStatus.Present;
    public WorkMode WorkMode { get; set; } = WorkMode.Office;
    public string? IpAddress { get; set; }
    public Guid? PolicyId { get; set; }
    public string? Notes { get; set; }
    public bool IsRegularized { get; set; }
}
