using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using FluentValidation;

namespace CrystalSpace.Application.DTOs;



public sealed record DepartmentDto(
    Guid Id, string Name, string Code, string? Description, Guid? ParentDepartmentId,
    Guid? ManagerEmployeeId, string? ManagerName, int EmployeeCount, bool IsActive);



public sealed record CreateDepartmentRequest(
    string Name, string Code, string? Description, Guid? ParentDepartmentId, Guid? ManagerEmployeeId);



public sealed record UpdateDepartmentRequest(
    string Name, string Code, string? Description, Guid? ParentDepartmentId, Guid? ManagerEmployeeId, bool IsActive);



public sealed record DesignationDto(Guid Id, string Title, int Level, string? Description, int EmployeeCount, bool IsActive);



public sealed record CreateDesignationRequest(string Title, int Level, string? Description);



public sealed record UpdateDesignationRequest(string Title, int Level, string? Description, bool IsActive);



public sealed record OrganizationalUnitDto(
    Guid Id, string Name, string Code, string Type, Guid? ParentId, Guid? HeadEmployeeId,
    string? Description, bool IsArchived, int MemberCount);



public sealed record OrganizationalUnitNodeDto(
    Guid Id, string Name, string Code, string Type, Guid? HeadEmployeeId,
    IReadOnlyList<OrganizationalUnitNodeDto> Children);



public sealed record CreateOrganizationalUnitRequest(
    string Name, string Code, string Type, Guid? ParentId, Guid? HeadEmployeeId, string? Description);



public sealed record UpdateOrganizationalUnitRequest(
    string Name, string Code, string Type, Guid? ParentId, Guid? HeadEmployeeId, string? Description);



public sealed record EmployeeAssignmentDto(
    Guid Id, Guid EmployeeId, string EmployeeName, Guid OrganizationalUnitId, string UnitName,
    string Role, bool IsPrimary, DateTime StartDate, DateTime? EndDate);



public sealed record CreateEmployeeAssignmentRequest(
    Guid EmployeeId, Guid OrganizationalUnitId, string Role, bool IsPrimary, DateTime? StartDate);



public sealed record ReportingRelationshipDto(
    Guid Id, Guid EmployeeId, string EmployeeName, Guid ManagerId, string ManagerName,
    string RelationshipType, bool IsPrimary);



public sealed record SetReportingRelationshipRequest(Guid EmployeeId, Guid ManagerId, string RelationshipType, bool IsPrimary);
