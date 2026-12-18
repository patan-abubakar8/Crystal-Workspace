namespace CrystalSpace.Domain.Enums;

/// <summary>Lifecycle checklist an employee record can carry.</summary>
public enum ChecklistKind { Onboarding, Offboarding }

/// <summary>State of a checklist as a whole. Derived from its items.</summary>
public enum ChecklistStatus { InProgress, Completed, Cancelled }

/// <summary>State of a single checklist item.</summary>
public enum ChecklistItemStatus { Pending, InProgress, Blocked, Completed, Skipped }

/// <summary>Who is accountable for completing a checklist item.</summary>
public enum ChecklistOwner { Hr, Manager, Employee, It, Finance }
