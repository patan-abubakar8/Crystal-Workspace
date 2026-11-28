using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using FluentValidation;

namespace CrystalSpace.Application.DTOs;



public sealed record CreateEmployeeRequest(
    string EmployeeCode,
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
    Guid DepartmentId,
    Guid DesignationId,
    Guid? ManagerId,
    string? WorkLocation,
    string? OfficeLocation,
    string? Address,
    string? City,
    string? Country,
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
    Guid? ManagerId,
    string? WorkLocation,
    string? OfficeLocation,
    string? Address,
    string? City,
    string? Country,
    string? BankName,
    string? BankAccountNumber,
    string? TaxId);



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
    Guid DepartmentId,
    string? DepartmentName,
    Guid DesignationId,
    string? DesignationTitle,
    Guid? ManagerId,
    string? ManagerName,
    string? WorkLocation,
    string? OfficeLocation,
    string? City,
    string? Country,
    string OnboardingStatus,
    Guid? UserId,
    DateTime CreatedAt);



public sealed record EmployeeDetailsDto(
    EmployeeDto Employee,
    EmergencyContactDto? EmergencyContact,
    IReadOnlyList<EmployeeDocumentDto> Documents);



public sealed record EmployeeDocumentDto(
    Guid Id, string Type, string Title, string FileName, string FileUrl,
    DateTime? IssuedAt, DateTime? ExpiresAt, bool IsVerified, string? Notes);



public sealed record AddEmployeeDocumentRequest(
    DocumentType Type, string Title, string FileName, string FileUrl,
    DateTime? IssuedAt, DateTime? ExpiresAt, string? Notes);



public sealed record EmergencyContactDto(Guid Id, string Name, string Relationship, string PhoneNumber, string? Email);



public sealed record UpsertEmergencyContactRequest(string Name, string Relationship, string PhoneNumber, string? Email);



public sealed record ChangeEmployeeStatusRequest(EmployeeStatus Status, DateTime? ExitDate);



public sealed class EmployeeQuery : PageQuery
{
    public Guid? DepartmentId { get; set; }
    public Guid? DesignationId { get; set; }
    public EmployeeStatus? Status { get; set; }
    public Guid? ManagerId { get; set; }
}



public sealed record EmployeeDraftDto(
    Guid Id, Guid OwnerUserId, int CurrentStep, string DataJson, string Status,
    Guid? SubmittedEmployeeId, string? ReviewNotes, DateTime CreatedAt, DateTime? UpdatedAt);



public sealed record CreateEmployeeDraftRequest(int CurrentStep, string? DataJson);



public sealed record UpdateEmployeeDraftRequest(int? CurrentStep, string? DataJson);



public sealed record ReviewEmployeeDraftRequest(bool Approve, string? ReviewNotes);



public sealed record EmployeeHistoryDto(Guid Id, string Action, string? Details, string PerformedBy, DateTime OccurredAt);
