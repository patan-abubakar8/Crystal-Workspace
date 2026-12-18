namespace CrystalSpace.Domain.Entities;

using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

public class ProjectUpdate : TenantEntity
{
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? CompletedWork { get; set; }
    public string? WorkInProgress { get; set; }
    public string? UpcomingWork { get; set; }
    public string? Risks { get; set; }
    public Guid AuthorUserId { get; set; }
    public ProjectUpdateVisibility Visibility { get; set; } = ProjectUpdateVisibility.Draft;
    public DateTime? PublishedAt { get; set; }
}
