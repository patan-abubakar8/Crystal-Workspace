namespace CrystalSpace.Domain.Entities;

using CrystalSpace.Domain.Common;

public class ProjectActivity : TenantEntity
{
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }
    public string Actor { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Entity { get; set; } = string.Empty;
    public Guid? EntityId { get; set; }
    public string? Details { get; set; }
}
