using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class OrganizationalUnit : TenantEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Type { get; set; } = "Team";
    public Guid? ParentId { get; set; }
    public Guid? HeadEmployeeId { get; set; }
    public string? Description { get; set; }
    public bool IsArchived { get; set; }
}
