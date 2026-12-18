using CrystalSpace.Api.Filters;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces.Services;
using CrystalSpace.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrystalSpace.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/employees")]
public sealed class EmployeesController(IUnitOfService services) : ControllerBase
{
    // ------------------------------------------------------------ directory

    [HttpGet]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> GetPaged([FromQuery] EmployeeQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<EmployeeDirectoryItemDto>>.Ok(await services.Employees.GetPagedAsync(query, ct)));

    [HttpGet("dashboard")]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> GetDashboard(CancellationToken ct) =>
        Ok(ApiResponse<EmployeeDashboardDto>.Ok(await services.Employees.GetDashboardAsync(ct)));

    [HttpGet("next-code")]
    [RequirePermission(PermissionCatalog.EmployeesCreate)]
    public async Task<IActionResult> GetNextCode(CancellationToken ct) =>
        Ok(ApiResponse<NextEmployeeCodeDto>.Ok(await services.Employees.GetNextCodeAsync(ct)));

    [HttpGet("check-duplicate")]
    [RequirePermission(PermissionCatalog.EmployeesCreate)]
    public async Task<IActionResult> CheckDuplicate(
        [FromQuery] string email, [FromQuery] string? phoneNumber, [FromQuery] Guid? excludeId, CancellationToken ct) =>
        Ok(ApiResponse<DuplicateCheckDto>.Ok(
            await services.Employees.CheckDuplicateAsync(email, phoneNumber, excludeId, ct)));

    [HttpGet("me")]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> GetMe(CancellationToken ct) =>
        Ok(ApiResponse<EmployeeDetailsDto>.Ok(await services.Employees.GetMeAsync(ct)));

    [HttpGet("export")]
    [RequirePermission(PermissionCatalog.EmployeesExport)]
    public async Task<IActionResult> Export([FromQuery] EmployeeQuery query, CancellationToken ct)
    {
        var csv = await services.Employees.ExportCsvAsync(query, ct);
        return File(csv, "text/csv", $"employees-{DateTime.UtcNow:yyyyMMdd-HHmm}.csv");
    }

    [HttpGet("{id:guid}")]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeDetailsDto>.Ok(await services.Employees.GetAsync(id, ct)));

    // ------------------------------------------------------------ commands

    [HttpPost]
    [RequirePermission(PermissionCatalog.EmployeesCreate)]
    public async Task<IActionResult> Create(CreateEmployeeRequest request, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeDto>.Ok(await services.Employees.CreateAsync(request, ct), "Employee created"));

    [HttpPost("import")]
    [RequirePermission(PermissionCatalog.EmployeesImport)]
    public async Task<IActionResult> Import(ImportEmployeesRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ImportEmployeesResultDto>.Ok(await services.Employees.ImportAsync(request, ct)));

    [HttpPost("bulk")]
    [RequirePermission(PermissionCatalog.EmployeesUpdate)]
    public async Task<IActionResult> Bulk(BulkEmployeeRequest request, CancellationToken ct) =>
        Ok(ApiResponse<BulkEmployeeResultDto>.Ok(await services.Employees.BulkAsync(request, ct)));

    [HttpPut("{id:guid}")]
    [RequirePermission(PermissionCatalog.EmployeesUpdate)]
    public async Task<IActionResult> Update(Guid id, UpdateEmployeeRequest request, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeDto>.Ok(await services.Employees.UpdateAsync(id, request, ct), "Employee updated"));

    [HttpPatch("{id:guid}/status")]
    [RequirePermission(PermissionCatalog.EmployeesUpdate)]
    public async Task<IActionResult> ChangeStatus(Guid id, ChangeEmployeeStatusRequest request, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeDto>.Ok(await services.Employees.ChangeStatusAsync(id, request, ct)));

    [HttpPost("{id:guid}/archive")]
    [RequirePermission(PermissionCatalog.EmployeesArchive)]
    public async Task<IActionResult> Archive(Guid id, ArchiveEmployeeRequest request, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeDto>.Ok(await services.Employees.ArchiveAsync(id, request, ct), "Employee archived"));

    [HttpPost("{id:guid}/restore")]
    [RequirePermission(PermissionCatalog.EmployeesArchive)]
    public async Task<IActionResult> Restore(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeDto>.Ok(await services.Employees.RestoreAsync(id, ct), "Employee restored"));

    [HttpDelete("{id:guid}")]
    [RequirePermission(PermissionCatalog.EmployeesDelete)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Employees.DeleteAsync(id, ct)));

    // ------------------------------------------------------------ profile tabs

    [HttpGet("{id:guid}/workspace")]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> GetWorkspace(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeWorkspaceDto>.Ok(await services.Employees.GetWorkspaceAsync(id, ct)));

    [HttpGet("{id:guid}/attendance")]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> GetAttendance(
        Guid id, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeAttendanceTabDto>.Ok(await services.Employees.GetAttendanceAsync(id, from, to, ct)));

    [HttpGet("{id:guid}/leaves")]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> GetLeaves(Guid id, [FromQuery] int? year, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeLeaveTabDto>.Ok(await services.Employees.GetLeavesAsync(id, year, ct)));

    [HttpGet("{id:guid}/projects")]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> GetProjects(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<EmployeeProjectDto>>.Ok(await services.Employees.GetProjectsAsync(id, ct)));

    [HttpGet("{id:guid}/tasks")]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> GetTasks(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<EmployeeTaskDto>>.Ok(await services.Employees.GetTasksAsync(id, ct)));

    [HttpGet("{id:guid}/time-logs")]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> GetTimeLogs(
        Guid id, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<EmployeeTimeLogDto>>.Ok(await services.Employees.GetTimeLogsAsync(id, from, to, ct)));

    [HttpGet("{id:guid}/assets")]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> GetAssets(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<EmployeeAssetDto>>.Ok(await services.Employees.GetAssetsAsync(id, ct)));

    [HttpGet("{id:guid}/compensation")]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> GetCompensation(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeCompensationDto>.Ok(await services.Employees.GetCompensationAsync(id, ct)));

    [HttpPost("{id:guid}/compensation")]
    [RequirePermission(PermissionCatalog.PayrollManage)]
    public async Task<IActionResult> CreateCompensationRevision(
        Guid id, UpsertSalaryStructureRequest request, CancellationToken ct) =>
        Ok(ApiResponse<SalaryStructureDto>.Ok(
            await services.Payroll.CreateRevisionAsync(id, request, ct), "Salary revision created"));

    [HttpPut("{id:guid}/compensation/{revisionId:guid}")]
    [RequirePermission(PermissionCatalog.PayrollManage)]
    public async Task<IActionResult> UpdateCompensationRevision(
        Guid id, Guid revisionId, UpsertSalaryStructureRequest request, CancellationToken ct) =>
        Ok(ApiResponse<SalaryStructureDto>.Ok(
            await services.Payroll.UpdateRevisionAsync(id, revisionId, request, ct), "Salary revision updated"));

    [HttpDelete("{id:guid}/compensation/{revisionId:guid}")]
    [RequirePermission(PermissionCatalog.PayrollManage)]
    public async Task<IActionResult> DeleteCompensationRevision(
        Guid id, Guid revisionId, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(
            await services.Payroll.DeleteRevisionAsync(id, revisionId, ct)));

    [HttpGet("{id:guid}/history")]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> GetHistory(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<EmployeeHistoryDto>>.Ok(await services.Employees.GetHistoryAsync(id, ct)));

    // ------------------------------------------------------------ documents

    [HttpGet("{id:guid}/documents")]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> GetDocuments(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<EmployeeDocumentDto>>.Ok(await services.Employees.GetDocumentsAsync(id, ct)));

    [HttpPost("{id:guid}/documents")]
    [RequirePermission(PermissionCatalog.EmployeesUpdate)]
    public async Task<IActionResult> AddDocument(Guid id, AddEmployeeDocumentRequest request, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeDocumentDto>.Ok(await services.Employees.AddDocumentAsync(id, request, ct), "Document added"));

    [HttpPost("{id:guid}/documents/upload")]
    [RequirePermission(PermissionCatalog.EmployeesUpdate)]
    [RequestSizeLimit(11 * 1024 * 1024)]
    public async Task<IActionResult> UploadDocument(
        Guid id,
        [FromForm] IFormFile file,
        [FromForm] DocumentType type,
        [FromForm] string title,
        [FromForm] DateTime? issuedAt,
        [FromForm] DateTime? expiresAt,
        [FromForm] string? notes,
        CancellationToken ct)
    {
        if (file is null || file.Length == 0)
            return BadRequest(ApiResponse<EmployeeDocumentDto>.Fail("Select a file to upload"));

        using var buffer = new MemoryStream();
        await file.CopyToAsync(buffer, ct);

        var command = new UploadEmployeeDocumentCommand(
            type, title, file.FileName, file.ContentType, buffer.ToArray(), issuedAt, expiresAt, notes);

        return Ok(ApiResponse<EmployeeDocumentDto>.Ok(
            await services.Employees.UploadDocumentAsync(id, command, ct), "Document uploaded"));
    }

    [HttpGet("documents/{documentId:guid}/download")]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> DownloadDocument(Guid documentId, CancellationToken ct)
    {
        var file = await services.Employees.GetDocumentFileAsync(documentId, ct);
        return File(file.Content, file.ContentType, file.FileName);
    }

    [HttpPost("documents/{documentId:guid}/verify")]
    [RequirePermission(PermissionCatalog.EmployeesUpdate)]
    public async Task<IActionResult> VerifyDocument(
        Guid documentId, VerifyEmployeeDocumentRequest request, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeDocumentDto>.Ok(await services.Employees.VerifyDocumentAsync(documentId, request, ct)));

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

    // ------------------------------------------------------------ onboarding / offboarding checklists

    [HttpGet("{id:guid}/checklists")]
    [RequirePermission(PermissionCatalog.EmployeesView)]
    public async Task<IActionResult> GetChecklists(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<EmployeeChecklistDto>>.Ok(
            await services.EmployeeChecklists.GetAsync(id, ct)));

    [HttpPost("{id:guid}/checklists")]
    [RequirePermission(PermissionCatalog.EmployeesUpdate)]
    public async Task<IActionResult> StartChecklist(
        Guid id, StartEmployeeChecklistRequest request, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeChecklistDto>.Ok(
            await services.EmployeeChecklists.StartAsync(id, request, ct), "Checklist started"));

    [HttpPatch("checklists/{checklistId:guid}/tasks/{taskId:guid}")]
    [RequirePermission(PermissionCatalog.EmployeesUpdate)]
    public async Task<IActionResult> UpdateChecklistTask(
        Guid checklistId, Guid taskId, UpdateChecklistTaskRequest request, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeChecklistDto>.Ok(
            await services.EmployeeChecklists.UpdateTaskAsync(checklistId, taskId, request, ct)));

    [HttpPost("checklists/{checklistId:guid}/tasks")]
    [RequirePermission(PermissionCatalog.EmployeesUpdate)]
    public async Task<IActionResult> AddChecklistTask(
        Guid checklistId, AddChecklistTaskRequest request, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeChecklistDto>.Ok(
            await services.EmployeeChecklists.AddTaskAsync(checklistId, request, ct), "Checklist item added"));

    [HttpDelete("checklists/{checklistId:guid}/tasks/{taskId:guid}")]
    [RequirePermission(PermissionCatalog.EmployeesUpdate)]
    public async Task<IActionResult> RemoveChecklistTask(Guid checklistId, Guid taskId, CancellationToken ct) =>
        Ok(ApiResponse<EmployeeChecklistDto>.Ok(
            await services.EmployeeChecklists.RemoveTaskAsync(checklistId, taskId, ct)));

    [HttpDelete("checklists/{checklistId:guid}")]
    [RequirePermission(PermissionCatalog.EmployeesUpdate)]
    public async Task<IActionResult> DeleteChecklist(Guid checklistId, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(
            await services.EmployeeChecklists.DeleteAsync(checklistId, ct)));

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
