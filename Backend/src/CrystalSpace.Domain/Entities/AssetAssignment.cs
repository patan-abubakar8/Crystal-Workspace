using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class AssetAssignment : TenantEntity
{
    public Guid AssetId { get; set; }
    public Asset? Asset { get; set; }
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReturnedAt { get; set; }
    public string ConditionOnAssign { get; set; } = "Good";
    public string? ConditionOnReturn { get; set; }
    public string? Notes { get; set; }
}
