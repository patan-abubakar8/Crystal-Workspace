namespace CrystalSpace.Domain.Entities;

using CrystalSpace.Domain.Common;

public class ProjectDocumentLink : TenantEntity
{
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? FileUrl { get; set; }
    public string? StorageKey { get; set; }
    public bool ClientVisible { get; set; }
}
