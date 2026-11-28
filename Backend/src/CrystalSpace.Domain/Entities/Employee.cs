using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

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
    public DateTime DateOfJoining { get; set; }
    public EmploymentType EmploymentType { get; set; } = EmploymentType.FullTime;
    public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;
    public Guid DepartmentId { get; set; }
    public Department? Department { get; set; }
    public Guid DesignationId { get; set; }
    public Designation? Designation { get; set; }
    public Guid? ManagerId { get; set; }
    public Employee? Manager { get; set; }
    public string? WorkLocation { get; set; }
    public string? OfficeLocation { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public string? BankName { get; set; }
    public string? BankAccountNumber { get; set; }
    public string? TaxId { get; set; }
    public DateTime? ProbationEndsAt { get; set; }
    public DateTime? ExitDate { get; set; }
    public string? PhotoUrl { get; set; }
    public EmploymentOnboardingStatus OnboardingStatus { get; set; } = EmploymentOnboardingStatus.Approved;

    public string FullName => $"{FirstName} {LastName}".Trim();
}
