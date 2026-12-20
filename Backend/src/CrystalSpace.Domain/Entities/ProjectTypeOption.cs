using CrystalSpace.Domain.Common;

namespace CrystalSpace.Domain.Entities;

public sealed class ProjectTypeOption : TenantEntity
{
    public string Name { get; set; } = string.Empty;
    public string NormalizedName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
