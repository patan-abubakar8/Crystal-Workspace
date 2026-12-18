using CrystalSpace.Domain.Entities;
using CrystalSpace.Application.DTOs;

namespace CrystalSpace.Application.Mappings;

public static class PeopleMappings
{
    public static DepartmentDto ToDto(this Department d, int employeeCount, string? managerName) =>
        new(d.Id, d.Name, d.Code, d.Description, d.ParentDepartmentId, d.ManagerEmployeeId, managerName, employeeCount, d.IsActive);

    public static DesignationDto ToDto(this Designation d, int employeeCount) =>
        new(d.Id, d.Title, d.Level, d.Description, employeeCount, d.IsActive);

    public static EmployeeDirectoryItemDto ToDirectoryDto(this Employee e) => new(
        Id: e.Id,
        EmployeeCode: e.EmployeeCode,
        FullName: e.FullName,
        FirstName: e.FirstName,
        LastName: e.LastName,
        Email: e.Email,
        PhoneNumber: e.PhoneNumber,
        PhotoUrl: e.PhotoUrl,
        DateOfJoining: e.DateOfJoining,
        EmploymentType: e.EmploymentType.ToString(),
        Status: e.Status.ToString(),
        OnboardingStatus: e.OnboardingStatus.ToString(),
        DepartmentId: e.DepartmentId,
        DepartmentName: e.Department?.Name,
        DesignationId: e.DesignationId,
        DesignationTitle: e.Designation?.Title,
        ManagerId: e.ManagerId,
        ManagerName: e.Manager?.FullName,
        WorkLocation: e.WorkLocation,
        OfficeLocation: e.OfficeLocation,
        ProfileCompletion: Common.EmployeeProfileCompletion.Calculate(e),
        IsArchived: e.ArchivedAt.HasValue,
        ArchivedAt: e.ArchivedAt);

    public static EmployeeDto ToDto(this Employee e) => new(
        Id: e.Id,
        EmployeeCode: e.EmployeeCode,
        FirstName: e.FirstName,
        MiddleName: e.MiddleName,
        LastName: e.LastName,
        FullName: e.FullName,
        Email: e.Email,
        PersonalEmail: e.PersonalEmail,
        PhoneNumber: e.PhoneNumber,
        AlternatePhone: e.AlternatePhone,
        DateOfBirth: e.DateOfBirth,
        Gender: e.Gender,
        MaritalStatus: e.MaritalStatus,
        DateOfJoining: e.DateOfJoining,
        EmploymentType: e.EmploymentType.ToString(),
        Status: e.Status.ToString(),
        WorkMode: e.WorkMode.ToString(),
        DepartmentId: e.DepartmentId,
        DepartmentName: e.Department?.Name,
        DesignationId: e.DesignationId,
        DesignationTitle: e.Designation?.Title,
        JobTitle: e.JobTitle,
        ManagerId: e.ManagerId,
        ManagerName: e.Manager?.FullName,
        WorkLocation: e.WorkLocation,
        OfficeLocation: e.OfficeLocation,
        Address: e.Address,
        PermanentAddress: e.PermanentAddress,
        City: e.City,
        Country: e.Country,
        PhotoUrl: e.PhotoUrl,
        ProbationEndsAt: e.ProbationEndsAt,
        ConfirmationDate: e.ConfirmationDate,
        NoticePeriodDays: e.NoticePeriodDays,
        LastWorkingDay: e.LastWorkingDay,
        WeeklyWorkingDays: e.WeeklyWorkingDays,
        OnboardingStatus: e.OnboardingStatus.ToString(),
        UserId: e.UserId,
        IsArchived: e.ArchivedAt.HasValue,
        ArchivedAt: e.ArchivedAt,
        ArchiveReason: e.ArchiveReason,
        ProfileCompletion: Common.EmployeeProfileCompletion.Calculate(e),
        CreatedAt: e.CreatedAt);

    public static EmergencyContactDto ToDto(this EmergencyContact c) =>
        new(c.Id, c.Name, c.Relationship, c.PhoneNumber, c.Email);

    public static EmployeeDocumentDto ToDto(this EmployeeDocument d) =>
        new(d.Id, d.Type.ToString(), d.Title, d.FileName, d.FileUrl, d.IssuedAt, d.ExpiresAt,
            d.IsVerified, d.VerifiedAt, d.VerifiedBy, d.UploadedBy, d.CreatedAt, d.Notes,
            d.ContentType, d.SizeBytes, d.StorageKey != null);

    public static EmployeeHistoryDto ToDto(this EmployeeHistory h) =>
        new(h.Id, h.Action, h.Entity, h.EntityId, h.Details, h.PreviousValue, h.NewValue,
            h.PerformedBy, h.OccurredAt);

    public static EmployeeSummaryDto ToSummaryDto(this Employee e) => new(
        e.Id, e.FullName, e.EmployeeCode, e.PhotoUrl, e.Department?.Name,
        e.Designation?.Title, e.Status.ToString(), e.DateOfJoining);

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
