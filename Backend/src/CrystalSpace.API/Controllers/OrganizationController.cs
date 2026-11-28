using CrystalSpace.Api.Filters;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrystalSpace.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/organization")]
public sealed class OrganizationController(IUnitOfService services) : ControllerBase
{
    // ------------------------------------------------------------ departments

    [HttpGet("departments")]
    [RequirePermission(PermissionCatalog.DepartmentsView)]
    public async Task<IActionResult> GetDepartments(CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<DepartmentDto>>.Ok(await services.Organization.GetDepartmentsAsync(ct)));

    [HttpGet("departments/{id:guid}")]
    [RequirePermission(PermissionCatalog.DepartmentsView)]
    public async Task<IActionResult> GetDepartment(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<DepartmentDto>.Ok(await services.Organization.GetDepartmentAsync(id, ct)));

    [HttpPost("departments")]
    [RequirePermission(PermissionCatalog.DepartmentsManage)]
    public async Task<IActionResult> CreateDepartment(CreateDepartmentRequest request, CancellationToken ct) =>
        Ok(ApiResponse<DepartmentDto>.Ok(await services.Organization.CreateDepartmentAsync(request, ct), "Department created"));

    [HttpPut("departments/{id:guid}")]
    [RequirePermission(PermissionCatalog.DepartmentsManage)]
    public async Task<IActionResult> UpdateDepartment(Guid id, UpdateDepartmentRequest request, CancellationToken ct) =>
        Ok(ApiResponse<DepartmentDto>.Ok(await services.Organization.UpdateDepartmentAsync(id, request, ct), "Department updated"));

    [HttpDelete("departments/{id:guid}")]
    [RequirePermission(PermissionCatalog.DepartmentsManage)]
    public async Task<IActionResult> DeleteDepartment(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Organization.DeleteDepartmentAsync(id, ct)));

    // ------------------------------------------------------------ designations

    [HttpGet("designations")]
    [RequirePermission(PermissionCatalog.DesignationsView)]
    public async Task<IActionResult> GetDesignations(CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<DesignationDto>>.Ok(await services.Organization.GetDesignationsAsync(ct)));

    [HttpGet("designations/{id:guid}")]
    [RequirePermission(PermissionCatalog.DesignationsView)]
    public async Task<IActionResult> GetDesignation(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<DesignationDto>.Ok(await services.Organization.GetDesignationAsync(id, ct)));

    [HttpPost("designations")]
    [RequirePermission(PermissionCatalog.DesignationsManage)]
    public async Task<IActionResult> CreateDesignation(CreateDesignationRequest request, CancellationToken ct) =>
        Ok(ApiResponse<DesignationDto>.Ok(await services.Organization.CreateDesignationAsync(request, ct), "Designation created"));

    [HttpPut("designations/{id:guid}")]
    [RequirePermission(PermissionCatalog.DesignationsManage)]
    public async Task<IActionResult> UpdateDesignation(Guid id, UpdateDesignationRequest request, CancellationToken ct) =>
        Ok(ApiResponse<DesignationDto>.Ok(await services.Organization.UpdateDesignationAsync(id, request, ct), "Designation updated"));

    [HttpDelete("designations/{id:guid}")]
    [RequirePermission(PermissionCatalog.DesignationsManage)]
    public async Task<IActionResult> DeleteDesignation(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Organization.DeleteDesignationAsync(id, ct)));

    // ------------------------------------------------------------ units

    [HttpGet("units")]
    [RequirePermission(PermissionCatalog.OrganizationView)]
    public async Task<IActionResult> GetUnits(CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<OrganizationalUnitDto>>.Ok(await services.Organization.GetUnitsAsync(ct)));

    [HttpGet("units/tree")]
    [RequirePermission(PermissionCatalog.OrganizationView)]
    public async Task<IActionResult> GetUnitTree(CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<OrganizationalUnitNodeDto>>.Ok(await services.Organization.GetUnitTreeAsync(ct)));

    [HttpGet("units/search")]
    [RequirePermission(PermissionCatalog.OrganizationView)]
    public async Task<IActionResult> SearchUnits([FromQuery] string? query, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<OrganizationalUnitDto>>.Ok(
            await services.Organization.SearchUnitsAsync(query ?? string.Empty, ct)));

    [HttpGet("units/{id:guid}")]
    [RequirePermission(PermissionCatalog.OrganizationView)]
    public async Task<IActionResult> GetUnit(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OrganizationalUnitDto>.Ok(await services.Organization.GetUnitAsync(id, ct)));

    [HttpGet("units/{id:guid}/children")]
    [RequirePermission(PermissionCatalog.OrganizationView)]
    public async Task<IActionResult> GetUnitChildren(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<OrganizationalUnitDto>>.Ok(await services.Organization.GetUnitChildrenAsync(id, ct)));

    [HttpPost("units")]
    [RequirePermission(PermissionCatalog.OrganizationManage)]
    public async Task<IActionResult> CreateUnit(CreateOrganizationalUnitRequest request, CancellationToken ct) =>
        Ok(ApiResponse<OrganizationalUnitDto>.Ok(await services.Organization.CreateUnitAsync(request, ct), "Unit created"));

    [HttpPut("units/{id:guid}")]
    [RequirePermission(PermissionCatalog.OrganizationManage)]
    public async Task<IActionResult> UpdateUnit(Guid id, UpdateOrganizationalUnitRequest request, CancellationToken ct) =>
        Ok(ApiResponse<OrganizationalUnitDto>.Ok(await services.Organization.UpdateUnitAsync(id, request, ct), "Unit updated"));

    [HttpPost("units/{id:guid}/archive")]
    [RequirePermission(PermissionCatalog.OrganizationManage)]
    public async Task<IActionResult> ArchiveUnit(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Organization.ArchiveUnitAsync(id, ct)));

    // ------------------------------------------------------------ assignments

    [HttpGet("assignments")]
    [RequirePermission(PermissionCatalog.OrganizationView)]
    public async Task<IActionResult> GetAssignments([FromQuery] Guid? unitId, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<EmployeeAssignmentDto>>.Ok(
            await services.Organization.GetAssignmentsAsync(unitId, ct)));

    [HttpPost("assignments")]
    [RequirePermission(PermissionCatalog.OrganizationManage)]
    public async Task<IActionResult> CreateAssignment(CreateEmployeeAssignmentRequest request, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeAssignmentDto>.Ok(
            await services.Organization.CreateAssignmentAsync(request, ct), "Assignment created"));

    [HttpPost("assignments/employees/{employeeId:guid}/transfer/{unitId:guid}")]
    [RequirePermission(PermissionCatalog.OrganizationManage)]
    public async Task<IActionResult> TransferEmployee(Guid employeeId, Guid unitId, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(
            await services.Organization.TransferEmployeeAsync(employeeId, unitId, ct)));

    [HttpDelete("assignments/{id:guid}")]
    [RequirePermission(PermissionCatalog.OrganizationManage)]
    public async Task<IActionResult> RemoveAssignment(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Organization.RemoveAssignmentAsync(id, ct)));

    // ------------------------------------------------------------ reporting

    [HttpGet("reporting")]
    [RequirePermission(PermissionCatalog.OrganizationView)]
    public async Task<IActionResult> GetReporting(CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<ReportingRelationshipDto>>.Ok(await services.Organization.GetReportingAsync(ct)));

    [HttpPost("reporting")]
    [RequirePermission(PermissionCatalog.OrganizationManage)]
    public async Task<IActionResult> SetReporting(SetReportingRelationshipRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ReportingRelationshipDto>.Ok(
            await services.Organization.SetReportingAsync(request, ct), "Reporting line saved"));

    [HttpDelete("reporting/{id:guid}")]
    [RequirePermission(PermissionCatalog.OrganizationManage)]
    public async Task<IActionResult> RemoveReporting(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Organization.RemoveReportingAsync(id, ct)));

    // ------------------------------------------------------------ history

    [HttpGet("history/employees/{employeeId:guid}")]
    [RequirePermission(PermissionCatalog.OrganizationView)]
    public async Task<IActionResult> GetEmployeeHistory(Guid employeeId, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<EmployeeHistoryDto>>.Ok(
            await services.Organization.GetEmployeeHistoryAsync(employeeId, ct)));

    [HttpGet("history/recent")]
    [RequirePermission(PermissionCatalog.OrganizationView)]
    public async Task<IActionResult> GetRecentHistory([FromQuery] int take, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<EmployeeHistoryDto>>.Ok(
            await services.Organization.GetRecentHistoryAsync(take <= 0 ? 25 : take, ct)));
}
