using CrystalSpace.Api.Filters;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrystalSpace.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/employees")]
public sealed class EmployeesController(IUnitOfService services) : ControllerBase
{
    [HttpGet]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> GetPaged([FromQuery] EmployeeQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<EmployeeDto>>.Ok(await services.Employees.GetPagedAsync(query, ct)));

    [HttpGet("{id:guid}")]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeDetailsDto>.Ok(await services.Employees.GetAsync(id, ct)));

    [HttpPost]
    [RequirePermission(PermissionCatalog.EmployeesCreate)]
    public async Task<IActionResult> Create(CreateEmployeeRequest request, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeDto>.Ok(await services.Employees.CreateAsync(request, ct), "Employee created"));

    [HttpPut("{id:guid}")]
    [RequirePermission(PermissionCatalog.EmployeesUpdate)]
    public async Task<IActionResult> Update(Guid id, UpdateEmployeeRequest request, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeDto>.Ok(await services.Employees.UpdateAsync(id, request, ct), "Employee updated"));

    [HttpPatch("{id:guid}/status")]
    [RequirePermission(PermissionCatalog.EmployeesUpdate)]
    public async Task<IActionResult> ChangeStatus(Guid id, ChangeEmployeeStatusRequest request, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeDto>.Ok(await services.Employees.ChangeStatusAsync(id, request, ct)));

    [HttpDelete("{id:guid}")]
    [RequirePermission(PermissionCatalog.EmployeesDelete)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Employees.DeleteAsync(id, ct)));

    [HttpGet("{id:guid}/history")]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> GetHistory(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<EmployeeHistoryDto>>.Ok(await services.Employees.GetHistoryAsync(id, ct)));

    [HttpGet("{id:guid}/documents")]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> GetDocuments(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<EmployeeDocumentDto>>.Ok(await services.Employees.GetDocumentsAsync(id, ct)));

    [HttpPost("{id:guid}/documents")]
    [RequirePermission(PermissionCatalog.EmployeesUpdate)]
    public async Task<IActionResult> AddDocument(Guid id, AddEmployeeDocumentRequest request, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeDocumentDto>.Ok(await services.Employees.AddDocumentAsync(id, request, ct), "Document added"));

    [HttpDelete("documents/{documentId:guid}")]
    [RequirePermission(PermissionCatalog.EmployeesUpdate)]
    public async Task<IActionResult> DeleteDocument(Guid documentId, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Employees.DeleteDocumentAsync(documentId, ct)));

    [HttpPut("{id:guid}/emergency-contact")]
    [RequirePermission(PermissionCatalog.EmployeesUpdate)]
    public async Task<IActionResult> UpsertEmergencyContact(
        Guid id, UpsertEmergencyContactRequest request, CancellationToken ct) =>
        Ok(ApiResponse<EmergencyContactDto>.Ok(
            await services.Employees.UpsertEmergencyContactAsync(id, request, ct)));

    // ------------------------------------------------------------ onboarding drafts

    [HttpGet("drafts")]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> GetDrafts([FromQuery] PageQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<EmployeeDraftDto>>.Ok(await services.Employees.GetDraftsAsync(query, ct)));

    [HttpGet("drafts/{id:guid}")]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> GetDraft(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeDraftDto>.Ok(await services.Employees.GetDraftAsync(id, ct)));

    [HttpPost("drafts")]
    [RequirePermission(PermissionCatalog.EmployeesCreate)]
    public async Task<IActionResult> CreateDraft(CreateEmployeeDraftRequest request, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeDraftDto>.Ok(await services.Employees.CreateDraftAsync(request, ct), "Draft created"));

    [HttpPut("drafts/{id:guid}")]
    [RequirePermission(PermissionCatalog.EmployeesCreate)]
    public async Task<IActionResult> UpdateDraft(Guid id, UpdateEmployeeDraftRequest request, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeDraftDto>.Ok(await services.Employees.UpdateDraftAsync(id, request, ct)));

    [HttpPost("drafts/{id:guid}/submit")]
    [RequirePermission(PermissionCatalog.EmployeesCreate)]
    public async Task<IActionResult> SubmitDraft(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeDraftDto>.Ok(await services.Employees.SubmitDraftAsync(id, ct), "Draft submitted"));

    [HttpPost("drafts/{id:guid}/review")]
    [RequirePermission(PermissionCatalog.EmployeesUpdate)]
    public async Task<IActionResult> ReviewDraft(Guid id, ReviewEmployeeDraftRequest request, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeDraftDto>.Ok(await services.Employees.ReviewDraftAsync(id, request, ct)));

    [HttpDelete("drafts/{id:guid}")]
    [RequirePermission(PermissionCatalog.EmployeesDelete)]
    public async Task<IActionResult> DeleteDraft(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Employees.DeleteDraftAsync(id, ct)));
}
