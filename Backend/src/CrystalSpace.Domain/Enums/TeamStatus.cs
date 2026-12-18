namespace CrystalSpace.Domain.Enums;

/// <summary>
/// Operational state of a team (organisational unit of type <c>Team</c>).
/// Stored as text, so values may be added without a lock-step client release.
/// </summary>
public enum TeamStatus
{
    Draft = 0,
    Active = 1,
    Inactive = 2,
    Archived = 3
}
