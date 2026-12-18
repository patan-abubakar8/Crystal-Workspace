using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

/// <summary>
/// Canonical workforce identity. Every module (attendance, leave, projects, assets,
/// payroll, documents) references this record through <see cref="Id"/>; no module
/// keeps its own copy of employee data.
/// </summary>
public class Employee : TenantEntity
{
    public Guid? UserId { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PersonalEmail { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string? AlternatePhone { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? MaritalStatus { get; set; }
    public string? PhotoUrl { get; set; }

    public DateTime DateOfJoining { get; set; }
    public EmploymentType EmploymentType { get; set; } = EmploymentType.FullTime;
    public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;
    public WorkMode WorkMode { get; set; } = WorkMode.Office;

    public Guid DepartmentId { get; set; }
    public Department? Department { get; set; }
    public Guid DesignationId { get; set; }
    public Designation? Designation { get; set; }
    public string? JobTitle { get; set; }
    public Guid? ManagerId { get; set; }
    public Employee? Manager { get; set; }
    public Guid? TeamId { get; set; }

    public string? WorkLocation { get; set; }
    public string? OfficeLocation { get; set; }
    public string? Address { get; set; }
    public string? PermanentAddress { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }

    public string? BankName { get; set; }
    public string? BankAccountNumber { get; set; }
    public string? TaxId { get; set; }

    public int? ProbationPeriodMonths { get; set; }
    public DateTime? ProbationEndsAt { get; set; }
    public DateTime? ConfirmationDate { get; set; }
    public int? NoticePeriodDays { get; set; }
    public DateTime? ResignationDate { get; set; }
    public DateTime? LastWorkingDay { get; set; }
    public DateTime? ExitDate { get; set; }

    public int WeeklyWorkingDays { get; set; } = 5;
    public Guid? AttendancePolicyId { get; set; }
    public Guid? LeavePolicyId { get; set; }

    public EmploymentOnboardingStatus OnboardingStatus { get; set; } = EmploymentOnboardingStatus.Approved;

    /// <summary>Set when an HR user archives the record. Archived records stay queryable and are never deleted.</summary>
    public DateTime? ArchivedAt { get; set; }
    public Guid? ArchivedByUserId { get; set; }
    public string? ArchiveReason { get; set; }

    public string FullName =>
        string.Join(' ', new[] { FirstName, MiddleName, LastName }.Where(part => !string.IsNullOrWhiteSpace(part)));

    public bool IsArchived => ArchivedAt.HasValue;
}
