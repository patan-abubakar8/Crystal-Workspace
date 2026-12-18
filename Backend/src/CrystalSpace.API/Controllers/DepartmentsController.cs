using CrystalSpace.Api.Filters;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrystalSpace.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/departments")]
public sealed class DepartmentsController(IUnitOfService services) : ControllerBase
{
    // ------------------------------------------------------------ reads

    [HttpGet]
    [RequirePermission(PermissionCatalog.DepartmentsView)]
    public async Task<IActionResult> GetPaged([FromQuery] DepartmentQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<DepartmentListItemDto>>.Ok(
            await services.Departments.GetPagedAsync(query, ct)));

    [HttpGet("dashboard")]
    [RequirePermission(PermissionCatalog.DepartmentsView)]
    public async Task<IActionResult> GetDashboard(CancellationToken ct) =>
        Ok(ApiResponse<DepartmentDashboardDto>.Ok(await services.Departments.GetDashboardAsync(ct)));

    [HttpGet("hierarchy")]
    [RequirePermission(PermissionCatalog.DepartmentsView)]
    public async Task<IActionResult> GetHierarchy(CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<DepartmentNodeDto>>.Ok(
            await services.Departments.GetHierarchyAsync(ct)));

    [HttpGet("next-code")]
    [RequirePermission(PermissionCatalog.DepartmentsManage)]
    public async Task<IActionResult> GetNextCode(CancellationToken ct) =>
        Ok(ApiResponse<object>.Ok(new { code = await services.Departments.GetNextCodeAsync(ct) }));

    [HttpGet("export")]
    [RequirePermission(PermissionCatalog.DepartmentsExport)]
    public async Task<IActionResult> Export([FromQuery] DepartmentQuery query, CancellationToken ct)
    {
        var csv = await services.Departments.ExportCsvAsync(query, ct);
        return File(csv, "text/csv", $"departments-{DateTime.UtcNow:yyyyMMdd-HHmm}.csv");
    }

    [HttpGet("transfers")]
    [RequirePermission(PermissionCatalog.DepartmentsView)]
    public async Task<IActionResult> GetTransfers([FromQuery] Guid? departmentId, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<DepartmentTransferDto>>.Ok(
            await services.Departments.GetTransfersAsync(departmentId, ct)));

    [HttpGet("{id:guid}")]
    [RequirePermission(PermissionCatalog.DepartmentsView)]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<DepartmentDetailDto>.Ok(await services.Departments.GetAsync(id, ct)));

    [HttpGet("{id:guid}/children")]
    [RequirePermission(PermissionCatalog.DepartmentsView)]
    public async Task<IActionResult> GetChildren(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<DepartmentListItemDto>>.Ok(
            await services.Departments.GetChildrenAsync(id, ct)));

    [HttpGet("{id:guid}/employees")]
    [RequirePermission(PermissionCatalog.DepartmentsView)]
    public async Task<IActionResult> GetEmployees(
        Guid id, [FromQuery] DepartmentEmployeeQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<EmployeeDirectoryItemDto>>.Ok(
            await services.Departments.GetEmployeesAsync(id, query, ct)));

    [HttpGet("{id:guid}/activity")]
    [RequirePermission(PermissionCatalog.DepartmentsView)]
    public async Task<IActionResult> GetActivity(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<DepartmentActivityDto>>.Ok(
            await services.Departments.GetActivityAsync(id, ct)));

    // ------------------------------------------------------------ commands

    [HttpPost]
    [RequirePermission(PermissionCatalog.DepartmentsManage)]
    public async Task<IActionResult> Create(CreateDepartmentRequest request, CancellationToken ct) =>
        Ok(ApiResponse<DepartmentDetailDto>.Ok(
            await services.Departments.CreateAsync(request, ct), "Department created"));

    [HttpPut("{id:guid}")]
    [RequirePermission(PermissionCatalog.DepartmentsManage)]
    public async Task<IActionResult> Update(Guid id, UpdateDepartmentRequest request, CancellationToken ct) =>
        Ok(ApiResponse<DepartmentDetailDto>.Ok(
            await services.Departments.UpdateAsync(id, request, ct), "Department updated"));

    [HttpPatch("{id:guid}/status")]
    [RequirePermission(PermissionCatalog.DepartmentsManage)]
    public async Task<IActionResult> ChangeStatus(
        Guid id, ChangeDepartmentStatusRequest request, CancellationToken ct) =>
        Ok(ApiResponse<DepartmentDetailDto>.Ok(
            await services.Departments.ChangeStatusAsync(id, request, ct)));

    [HttpPatch("{id:guid}/leadership")]
    [RequirePermission(PermissionCatalog.DepartmentsManage)]
    public async Task<IActionResult> AssignLeadership(
        Guid id, AssignDepartmentLeadershipRequest request, CancellationToken ct) =>
        Ok(ApiResponse<DepartmentDetailDto>.Ok(
            await services.Departments.AssignLeadershipAsync(id, request, ct), "Leadership updated"));

    [HttpPost("{id:guid}/archive")]
    [RequirePermission(PermissionCatalog.DepartmentsArchive)]
    public async Task<IActionResult> Archive(Guid id, ArchiveDepartmentRequest request, CancellationToken ct) =>
        Ok(ApiResponse<DepartmentDetailDto>.Ok(
            await services.Departments.ArchiveAsync(id, request, ct), "Department archived"));

    [HttpPost("{id:guid}/restore")]
    [RequirePermission(PermissionCatalog.DepartmentsArchive)]
    public async Task<IActionResult> Restore(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<DepartmentDetailDto>.Ok(
            await services.Departments.RestoreAsync(id, ct), "Department restored"));

    [HttpPost("{id:guid}/employees")]
    [RequirePermission(PermissionCatalog.DepartmentsManage)]
    public async Task<IActionResult> AssignEmployees(
        Guid id, AssignDepartmentEmployeesRequest request, CancellationToken ct) =>
        Ok(ApiResponse<DepartmentAssignmentResultDto>.Ok(
            await services.Departments.AssignEmployeesAsync(id, request, ct), "Employees assigned"));

    [HttpDelete("{id:guid}")]
    [RequirePermission(PermissionCatalog.DepartmentsManage)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Departments.DeleteAsync(id, ct)));
}
