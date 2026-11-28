using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class LeavePolicyAssignment : TenantEntity
{
    public Guid LeavePolicyId { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? EmployeeId { get; set; }
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
}
