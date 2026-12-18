using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Application.DTOs;

// ---------------------------------------------------------------- reads

/// <summary>Compact shape used by selectors and the legacy organization endpoints.</summary>
public sealed record DepartmentDto(
    Guid Id, string Name, string Code, string? Description, Guid? ParentDepartmentId,
    Guid? ManagerEmployeeId, string? ManagerName, int EmployeeCount, bool IsActive);

public sealed record DepartmentListItemDto(
    Guid Id, string Name, string Code, string? Description, string? Category, string? LogoUrl,
    string Status, Guid? ParentDepartmentId, string? ParentName,
    Guid? ManagerEmployeeId, string? ManagerName,
    string? Location, string? CostCenterCode, string? Email, string? ContactNumber,
    int EmployeeCount, int ChildCount, int TeamCount, int Level, bool IsArchived,
    DateTime CreatedAt, DateTime? UpdatedAt);

public sealed record DepartmentDetailDto(
    Guid Id, string Name, string Code, string? Description, string? Category, string? LogoUrl,
    string Status, Guid? ParentDepartmentId, string? ParentName,
    Guid? ManagerEmployeeId, string? ManagerName,
    Guid? AssistantManagerEmployeeId, string? AssistantManagerName,
    Guid? AdministratorEmployeeId, string? AdministratorName,
    Guid? ReportingManagerEmployeeId, string? ReportingManagerName,
    string? Location, string? OfficeLocation, string? CostCenterCode, string? Email, string? ContactNumber,
    DateOnly? EffectiveFrom, bool IsArchived, DateTime? ArchivedAt, string? ArchiveReason,
    int EmployeeCount, int ActiveEmployeeCount, int ChildCount, int TeamCount, int Level,
    DateTime CreatedAt, DateTime? UpdatedAt,
    IReadOnlyList<DepartmentListItemDto> Children,
    IReadOnlyList<DepartmentLeaderDto> Leadership);

public sealed record DepartmentLeaderDto(
    Guid EmployeeId, string FullName, string Role, string? DesignationTitle,
    string? PhotoUrl, string Status);

public sealed record DepartmentNodeDto(
    Guid Id, string Name, string Code, string Status, string? ManagerName,
    int EmployeeCount, int Level, IReadOnlyList<DepartmentNodeDto> Children);

public sealed record DepartmentActivityDto(
    Guid Id, string Action, string Entity, Guid? EntityId, string? Details,
    string? PreviousValue, string? NewValue, string PerformedBy, DateTime OccurredAt);

public sealed record DepartmentTransferDto(
    Guid Id, Guid EmployeeId, string EmployeeName, string EmployeeCode,
    Guid? FromDepartmentId, string? FromDepartmentName,
    Guid ToDepartmentId, string ToDepartmentName,
    Guid? ManagerEmployeeId, string? ManagerName,
    DateOnly EffectiveDate, string? Reason, string PerformedBy, DateTime OccurredAt);

public sealed record DepartmentAttentionDto(Guid DepartmentId, string Name, string Reason, string Severity);

public sealed record DepartmentDashboardDto(
    int TotalDepartments,
    int ActiveDepartments,
    int InactiveDepartments,
    int DraftDepartments,
    int ArchivedDepartments,
    int TotalEmployees,
    int DepartmentsWithoutManager,
    int DepartmentsWithoutEmployees,
    int NewThisMonth,
    int UnassignedEmployees,
    IReadOnlyList<GroupCountDto> ByCategory,
    IReadOnlyList<GroupCountDto> HeadcountByDepartment,
    IReadOnlyList<DepartmentListItemDto> RecentlyCreated,
    IReadOnlyList<DepartmentListItemDto> RecentlyUpdated,
    IReadOnlyList<DepartmentListItemDto> WithoutManagers,
    IReadOnlyList<DepartmentListItemDto> EmptyDepartments,
    IReadOnlyList<DepartmentActivityDto> RecentActivity,
    IReadOnlyList<DepartmentAttentionDto> NeedsAttention);

// ---------------------------------------------------------------- commands

public sealed record CreateDepartmentRequest(
    string? Name,
    string? Code,
    string? Description,
    string? Category,
    string? LogoUrl,
    DepartmentStatus? Status,
    Guid? ParentDepartmentId,
    Guid? ManagerEmployeeId,
    Guid? AssistantManagerEmployeeId,
    Guid? AdministratorEmployeeId,
    Guid? ReportingManagerEmployeeId,
    string? Location,
    string? OfficeLocation,
    string? CostCenterCode,
    string? Email,
    string? ContactNumber,
    DateOnly? EffectiveFrom);

public sealed record UpdateDepartmentRequest(
    string? Name,
    string? Code,
    string? Description,
    string? Category,
    string? LogoUrl,
    DepartmentStatus? Status,
    Guid? ParentDepartmentId,
    Guid? ManagerEmployeeId,
    Guid? AssistantManagerEmployeeId,
    Guid? AdministratorEmployeeId,
    Guid? ReportingManagerEmployeeId,
    string? Location,
    string? OfficeLocation,
    string? CostCenterCode,
    string? Email,
    string? ContactNumber,
    DateOnly? EffectiveFrom);

public sealed record ChangeDepartmentStatusRequest(DepartmentStatus Status, string? Reason);

public sealed record ArchiveDepartmentRequest(string? Reason);

public sealed record AssignDepartmentLeadershipRequest(
    Guid? ManagerEmployeeId,
    Guid? AssistantManagerEmployeeId,
    Guid? AdministratorEmployeeId,
    Guid? ReportingManagerEmployeeId);

public sealed record AssignDepartmentEmployeesRequest(
    IReadOnlyList<Guid> EmployeeIds,
    Guid? TeamId,
    Guid? ManagerEmployeeId,
    DateOnly? EffectiveDate,
    string? Reason);

public sealed record DepartmentAssignmentResultDto(int Moved, int Unchanged, IReadOnlyList<string> Skipped);

// ---------------------------------------------------------------- query

public sealed class DepartmentQuery : PageQuery
{
    public DepartmentStatus? Status { get; set; }
    public Guid? ParentDepartmentId { get; set; }
    public Guid? ManagerEmployeeId { get; set; }
    public string? Category { get; set; }
    public string? Location { get; set; }
    public bool? WithoutManager { get; set; }
    public bool IncludeArchived { get; set; }
    public bool? ArchivedOnly { get; set; }
}

/// <summary>Filters for the employee list inside a department.</summary>
public sealed class DepartmentEmployeeQuery : PageQuery
{
    public string? Status { get; set; }
    public Guid? DesignationId { get; set; }
}
