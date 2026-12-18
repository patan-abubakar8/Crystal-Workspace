namespace CrystalSpace.Domain.Enums;

public enum ApprovalState
{
    Draft,
    Submitted,
    PendingInternal,
    InternallyApproved,
    InternallyRejected,
    PendingClient,
    ClientApproved,
    ClientRejected,
    ClarificationRequested,
    Locked
}
