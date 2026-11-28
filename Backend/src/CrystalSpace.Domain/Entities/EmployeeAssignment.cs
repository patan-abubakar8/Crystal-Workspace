using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class EmployeeAssignment : TenantEntity
{
    public Guid EmployeeId { get; set; }
    public Guid OrganizationalUnitId { get; set; }
    public OrganizationalUnit? OrganizationalUnit { get; set; }
    public string Role { get; set; } = "Member";
    public bool IsPrimary { get; set; }
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime? EndDate { get; set; }
}
