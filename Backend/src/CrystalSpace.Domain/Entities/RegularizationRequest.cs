using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class RegularizationRequest : TenantEntity
{
    public Guid EmployeeId { get; set; }
    public Guid? AttendanceRecordId { get; set; }
    public DateOnly Date { get; set; }
    public DateTime? RequestedClockIn { get; set; }
    public DateTime? RequestedClockOut { get; set; }
    public string Reason { get; set; } = string.Empty;
    public RequestDecision Status { get; set; } = RequestDecision.Pending;
    public Guid? ReviewedByUserId { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewComment { get; set; }
}
