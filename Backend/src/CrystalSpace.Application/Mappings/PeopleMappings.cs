using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Entities;
using FluentValidation;
using CrystalSpace.Application.DTOs;

namespace CrystalSpace.Application.Mappings;

public static class PeopleMappings
{
    public static DepartmentDto ToDto(this Department d, int employeeCount, string? managerName) =>
        new(d.Id, d.Name, d.Code, d.Description, d.ParentDepartmentId, d.ManagerEmployeeId, managerName, employeeCount, d.IsActive);

    public static DesignationDto ToDto(this Designation d, int employeeCount) =>
        new(d.Id, d.Title, d.Level, d.Description, employeeCount, d.IsActive);

    public static EmployeeDto ToDto(this Employee e) => new(
        e.Id, e.EmployeeCode, e.FirstName, e.MiddleName, e.LastName, e.FullName, e.Email,
        e.PersonalEmail, e.PhoneNumber, e.AlternatePhone, e.DateOfBirth, e.Gender, e.MaritalStatus,
        e.DateOfJoining, e.EmploymentType.ToString(), e.Status.ToString(),
        e.DepartmentId, e.Department?.Name, e.DesignationId, e.Designation?.Title,
        e.ManagerId, e.Manager?.FullName, e.WorkLocation, e.OfficeLocation, e.City, e.Country,
        e.OnboardingStatus.ToString(), e.UserId, e.CreatedAt);

    public static EmergencyContactDto ToDto(this EmergencyContact c) =>
        new(c.Id, c.Name, c.Relationship, c.PhoneNumber, c.Email);

    public static EmployeeDocumentDto ToDto(this EmployeeDocument d) =>
        new(d.Id, d.Type.ToString(), d.Title, d.FileName, d.FileUrl, d.IssuedAt, d.ExpiresAt, d.IsVerified, d.Notes);

    public static EmployeeHistoryDto ToDto(this EmployeeHistory h) =>
        new(h.Id, h.Action, h.Details, h.PerformedBy, h.OccurredAt);

    public static EmployeeDraftDto ToDto(this EmployeeDraft d) => new(
        d.Id, d.OwnerUserId, d.CurrentStep, d.DataJson, d.Status.ToString(),
        d.SubmittedEmployeeId, d.ReviewNotes, d.CreatedAt, d.UpdatedAt);

    public static OrganizationalUnitDto ToDto(this OrganizationalUnit u, int memberCount) =>
        new(u.Id, u.Name, u.Code, u.Type, u.ParentId, u.HeadEmployeeId, u.Description, u.IsArchived, memberCount);

    public static EmployeeAssignmentDto ToDto(this EmployeeAssignment a, string employeeName, string unitName) =>
        new(a.Id, a.EmployeeId, employeeName, a.OrganizationalUnitId, unitName, a.Role, a.IsPrimary, a.StartDate, a.EndDate);

    public static ReportingRelationshipDto ToDto(this ReportingRelationship r, string employeeName, string managerName) =>
        new(r.Id, r.EmployeeId, employeeName, r.ManagerId, managerName, r.RelationshipType, r.IsPrimary);
}
