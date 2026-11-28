using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class ProjectMember : TenantEntity
{
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }
    public Guid EmployeeId { get; set; }
    public Employee? Employee { get; set; }
    public string Role { get; set; } = "Member";
    public double AllocatedHours { get; set; }
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public DateOnly? EndDate { get; set; }
}
