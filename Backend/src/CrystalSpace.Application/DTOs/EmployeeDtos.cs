using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Application.DTOs;

// ---------------------------------------------------------------- commands

public sealed record CreateEmployeeRequest(
    string? EmployeeCode,
    string FirstName,
    string? MiddleName,
    string LastName,
    string Email,
    string? PersonalEmail,
    string PhoneNumber,
    string? AlternatePhone,
    DateTime? DateOfBirth,
    string? Gender,
    string? MaritalStatus,
    DateTime DateOfJoining,
    EmploymentType EmploymentType,
    EmployeeStatus? Status,
    Guid DepartmentId,
    Guid DesignationId,
    string? JobTitle,
    Guid? ManagerId,
    string? WorkLocation,
    string? OfficeLocation,
    WorkMode WorkMode,
    string? Address,
    string? PermanentAddress,
    string? City,
    string? Country,
    string? PhotoUrl,
    int? ProbationPeriodMonths,
    DateTime? ConfirmationDate,
    int? NoticePeriodDays,
    int? WeeklyWorkingDays,
    Guid? AttendancePolicyId,
    Guid? LeavePolicyId,
    string? BankName,
    string? BankAccountNumber,
    string? TaxId,
    bool CreateLogin,
    string? TemporaryPassword);

public sealed record UpdateEmployeeRequest(
    string FirstName,
    string? MiddleName,
    string LastName,
    string Email,
    string? PersonalEmail,
    string PhoneNumber,
    string? AlternatePhone,
    DateTime? DateOfBirth,
    string? Gender,
    string? MaritalStatus,
    DateTime DateOfJoining,
    EmploymentType EmploymentType,
    EmployeeStatus Status,
    Guid DepartmentId,
    Guid DesignationId,
    string? JobTitle,
    Guid? ManagerId,
    string? WorkLocation,
    string? OfficeLocation,
    WorkMode WorkMode,
    string? Address,
    string? PermanentAddress,
    string? City,
    string? Country,
    string? PhotoUrl,
    int? ProbationPeriodMonths,
    DateTime? ConfirmationDate,
    int? NoticePeriodDays,
    int? WeeklyWorkingDays,
    Guid? AttendancePolicyId,
    Guid? LeavePolicyId);

public sealed record ChangeEmployeeStatusRequest(EmployeeStatus Status, DateTime? ExitDate, string? Reason);

public sealed record ArchiveEmployeeRequest(string? Reason);

public enum BulkEmployeeAction { Activate, Deactivate, Archive, Restore }

public sealed record BulkEmployeeRequest(IReadOnlyList<Guid> EmployeeIds, BulkEmployeeAction Action);

public sealed record BulkEmployeeResultDto(int Updated, IReadOnlyList<string> Skipped);

public sealed record ImportEmployeesRequest(IReadOnlyList<CreateEmployeeRequest> Employees);

public sealed record ImportEmployeeFailureDto(int Row, string? EmployeeCode, string Message);

public sealed record ImportEmployeesResultDto(int Created, int Failed, IReadOnlyList<ImportEmployeeFailureDto> Failures);

// ---------------------------------------------------------------- reads

/// <summary>Safe projection for the directory; excludes personal, bank and salary data.</summary>
public sealed record EmployeeDirectoryItemDto(
    Guid Id,
    string EmployeeCode,
    string FullName,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string? PhotoUrl,
    DateTime DateOfJoining,
    string EmploymentType,
    string Status,
    string OnboardingStatus,
    Guid DepartmentId,
    string? DepartmentName,
    Guid DesignationId,
    string? DesignationTitle,
    Guid? ManagerId,
    string? ManagerName,
    string? WorkLocation,
    string? OfficeLocation,
    int ProfileCompletion,
    bool IsArchived,
    DateTime? ArchivedAt);

public sealed record EmployeeDto(
    Guid Id,
    string EmployeeCode,
    string FirstName,
    string? MiddleName,
    string LastName,
    string FullName,
    string Email,
    string? PersonalEmail,
    string PhoneNumber,
    string? AlternatePhone,
    DateTime? DateOfBirth,
    string? Gender,
    string? MaritalStatus,
    DateTime DateOfJoining,
    string EmploymentType,
    string Status,
    string WorkMode,
    Guid DepartmentId,
    string? DepartmentName,
    Guid DesignationId,
    string? DesignationTitle,
    string? JobTitle,
    Guid? ManagerId,
    string? ManagerName,
    string? WorkLocation,
    string? OfficeLocation,
    string? Address,
    string? PermanentAddress,
    string? City,
    string? Country,
    string? PhotoUrl,
    DateTime? ProbationEndsAt,
    DateTime? ConfirmationDate,
    int? NoticePeriodDays,
    DateTime? LastWorkingDay,
    int WeeklyWorkingDays,
    string OnboardingStatus,
    Guid? UserId,
    bool IsArchived,
    DateTime? ArchivedAt,
    string? ArchiveReason,
    int ProfileCompletion,
    DateTime CreatedAt);

public sealed record EmployeeDetailsDto(
    EmployeeDto Employee,
    bool CanViewSensitive,
    EmergencyContactDto? EmergencyContact,
    IReadOnlyList<EmployeeDocumentDto> Documents);

public sealed record EmployeeDocumentDto(
    Guid Id, string Type, string Title, string FileName, string FileUrl,
    DateTime? IssuedAt, DateTime? ExpiresAt, bool IsVerified, DateTime? VerifiedAt,
    string? VerifiedBy, string? UploadedBy, DateTime UploadedAt, string? Notes,
    string? ContentType, long? SizeBytes, bool HasStoredFile);

public sealed record AddEmployeeDocumentRequest(
    DocumentType Type, string Title, string FileName, string FileUrl,
    DateTime? IssuedAt, DateTime? ExpiresAt, string? Notes);

public sealed record VerifyEmployeeDocumentRequest(bool IsVerified);

public sealed record EmergencyContactDto(Guid Id, string Name, string Relationship, string PhoneNumber, string? Email);

public sealed record UpsertEmergencyContactRequest(string Name, string Relationship, string PhoneNumber, string? Email);

public sealed record EmployeeHistoryDto(
    Guid Id, string Action, string Entity, Guid? EntityId, string? Details,
    string? PreviousValue, string? NewValue, string PerformedBy, DateTime OccurredAt);

public sealed record NextEmployeeCodeDto(string EmployeeCode);

public sealed record DuplicateCheckDto(bool HasDuplicate, Guid? EmployeeId, string? FullName, string? MatchedField);

// ---------------------------------------------------------------- dashboard

public sealed record EmployeeDashboardDto(
    int TotalEmployees,
    int ActiveEmployees,
    int OnLeave,
    int NewThisMonth,
    int PendingOnboarding,
    int OnProbation,
    int ServingNotice,
    int Exited,
    IReadOnlyList<GroupCountDto> ByDepartment,
    IReadOnlyList<GroupCountDto> ByEmploymentType,
    IReadOnlyList<EmployeeSummaryDto> RecentJoiners,
    IReadOnlyList<UpcomingDateDto> UpcomingBirthdays,
    IReadOnlyList<AnniversaryDto> UpcomingAnniversaries,
    int PendingDocuments,
    IReadOnlyList<EmployeeHistoryDto> RecentActivities,
    IReadOnlyList<EmployeeAttentionDto> NeedsAttention);

public sealed record EmployeeSummaryDto(
    Guid Id, string FullName, string EmployeeCode, string? PhotoUrl,
    string? DepartmentName, string? DesignationTitle, string Status, DateTime DateOfJoining);

public sealed record UpcomingDateDto(
    Guid EmployeeId, string FullName, string? PhotoUrl, DateTime Date, int DaysUntil, int? Years);

public sealed record AnniversaryDto(
    Guid EmployeeId, string FullName, string? PhotoUrl, DateTime DateOfJoining, int Years, int DaysUntil);

public sealed record EmployeeAttentionDto(
    Guid EmployeeId, string FullName, string Reason, string Severity);

// ---------------------------------------------------------------- unified profile

public sealed record EmployeeWorkspaceDto(
    EmployeeDto Employee,
    int PresentDays,
    int AbsentDays,
    int LateDays,
    double TotalHours,
    double AvailableLeaveDays,
    int ActiveProjects,
    int OpenTasks,
    int OverdueTasks,
    int DocumentCount,
    int PendingDocumentCount,
    int ActiveAssets,
    IReadOnlyList<EmployeeHistoryDto> RecentActivity);

public sealed record EmployeeAttendanceRecordDto(
    Guid Id, DateOnly Date, DateTime? ClockIn, DateTime? ClockOut,
    int TotalMinutes, string Status, string WorkMode);

public sealed record EmployeeAttendanceTabDto(
    int PresentDays, int AbsentDays, int LateDays, int LeaveDays, double TotalHours,
    IReadOnlyList<EmployeeAttendanceRecordDto> Records);

public sealed record EmployeeLeaveBalanceDto(
    Guid Id, string LeaveType, int Year, double EntitledDays, double UsedDays, double AvailableDays);

public sealed record EmployeeLeaveRequestDto(
    Guid Id, string LeaveType, DateOnly StartDate, DateOnly EndDate, double TotalDays,
    string Status, DateTime AppliedAt, string? Reason);

public sealed record EmployeeLeaveTabDto(
    IReadOnlyList<EmployeeLeaveBalanceDto> Balances,
    IReadOnlyList<EmployeeLeaveRequestDto> Requests);

public sealed record EmployeeProjectDto(
    Guid ProjectId, string Name, string Code, string Role, string Status,
    DateOnly StartDate, DateOnly? EndDate, double AllocatedHours);

public sealed record EmployeeTaskDto(
    Guid Id, string Title, string ProjectName, string Status, string Priority,
    DateOnly? DueDate, double EstimatedHours, double ActualHours, bool IsOverdue);

public sealed record EmployeeTimeLogDto(
    Guid Id, DateOnly Date, string ProjectName, string? TaskTitle,
    double Hours, bool Billable, string? Description);

public sealed record EmployeeAssetDto(
    Guid AssignmentId, Guid AssetId, string AssetTag, string Name, string? Category,
    string? SerialNumber, DateTime AssignedAt, DateTime? ReturnedAt,
    string ConditionOnAssign, string? ConditionOnReturn);

public sealed record CompensationComponentDto(string Label, decimal Amount, string Kind);

public sealed record SalaryRevisionDto(
    Guid Id, DateOnly EffectiveFrom, DateOnly? EffectiveTo,
    decimal Gross, decimal Net, decimal Basic, decimal Hra, decimal Conveyance,
    decimal MedicalAllowance, decimal SpecialAllowance, decimal ProvidentFund,
    decimal ProfessionalTax, decimal Tds, string Currency, string? Reason, bool IsActive);

public sealed record EmployeeCompensationDto(
    bool CanView, string? Currency, decimal? Gross, decimal? Net,
    IReadOnlyList<CompensationComponentDto> Components,
    IReadOnlyList<SalaryRevisionDto> History);

// ---------------------------------------------------------------- query

public sealed class EmployeeQuery : PageQuery
{
    public Guid? DepartmentId { get; set; }
    public Guid? DesignationId { get; set; }
    public EmployeeStatus? Status { get; set; }
    public EmploymentType? EmploymentType { get; set; }
    public Guid? ManagerId { get; set; }
    public string? WorkLocation { get; set; }
    public DateOnly? JoiningFrom { get; set; }
    public DateOnly? JoiningTo { get; set; }
    public bool IncludeArchived { get; set; }
    public bool? ArchivedOnly { get; set; }
}

// ---------------------------------------------------------------- drafts

public sealed record EmployeeDraftDto(
    Guid Id, Guid OwnerUserId, int CurrentStep, string DataJson, string Status,
    Guid? SubmittedEmployeeId, string? ReviewNotes, DateTime CreatedAt, DateTime? UpdatedAt);

public sealed record CreateEmployeeDraftRequest(int CurrentStep, string? DataJson);

public sealed record UpdateEmployeeDraftRequest(int? CurrentStep, string? DataJson);

public sealed record ReviewEmployeeDraftRequest(bool Approve, string? ReviewNotes);
