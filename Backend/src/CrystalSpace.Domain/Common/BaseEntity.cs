namespace CrystalSpace.Domain.Common;

/// <summary>
/// Base type for every persisted entity. Uses GUID v7 identifiers so keys remain
/// sortable by creation time.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
}
