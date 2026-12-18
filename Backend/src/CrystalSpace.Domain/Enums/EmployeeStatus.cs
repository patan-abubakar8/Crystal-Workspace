namespace CrystalSpace.Domain.Enums;

/// <summary>
/// Employee lifecycle states. Values are persisted as strings, so new states can be
/// appended without rewriting existing rows. <see cref="Resigned"/> and
/// <see cref="Terminated"/> are retained for historical records; new records should use
/// <see cref="NoticePeriod"/> and <see cref="Exited"/>.
/// </summary>
public enum EmployeeStatus
{
    Draft,
    Invited,
    Onboarding,
    Active,
    Probation,
    OnLeave,
    Suspended,
    NoticePeriod,
    Resigned,
    Terminated,
    Exited
}
