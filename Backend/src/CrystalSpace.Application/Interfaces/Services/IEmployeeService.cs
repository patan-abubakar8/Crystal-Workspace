using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;

namespace CrystalSpace.Application.Interfaces.Services;

public interface IEmployeeService
{
    Task<PagedResult<EmployeeDirectoryItemDto>> GetPagedAsync(EmployeeQuery query, CancellationToken ct = default);
    Task<EmployeeDetailsDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<EmployeeDetailsDto> GetMeAsync(CancellationToken ct = default);
    Task<NextEmployeeCodeDto> GetNextCodeAsync(CancellationToken ct = default);
    Task<DuplicateCheckDto> CheckDuplicateAsync(string email, string? phoneNumber, Guid? excludeId, CancellationToken ct = default);

    Task<EmployeeDto> CreateAsync(CreateEmployeeRequest request, CancellationToken ct = default);
    Task<EmployeeDto> UpdateAsync(Guid id, UpdateEmployeeRequest request, CancellationToken ct = default);
    Task<EmployeeDto> ChangeStatusAsync(Guid id, ChangeEmployeeStatusRequest request, CancellationToken ct = default);
    Task<EmployeeDto> ArchiveAsync(Guid id, ArchiveEmployeeRequest request, CancellationToken ct = default);
    Task<EmployeeDto> RestoreAsync(Guid id, CancellationToken ct = default);
    Task<BulkEmployeeResultDto> BulkAsync(BulkEmployeeRequest request, CancellationToken ct = default);
    Task<ImportEmployeesResultDto> ImportAsync(ImportEmployeesRequest request, CancellationToken ct = default);
    Task<byte[]> ExportCsvAsync(EmployeeQuery query, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(Guid id, CancellationToken ct = default);

    Task<EmployeeDashboardDto> GetDashboardAsync(CancellationToken ct = default);

    Task<EmployeeWorkspaceDto> GetWorkspaceAsync(Guid id, CancellationToken ct = default);
    Task<EmployeeAttendanceTabDto> GetAttendanceAsync(Guid id, DateOnly? from, DateOnly? to, CancellationToken ct = default);
    Task<EmployeeLeaveTabDto> GetLeavesAsync(Guid id, int? year, CancellationToken ct = default);
    Task<IReadOnlyList<EmployeeProjectDto>> GetProjectsAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<EmployeeTaskDto>> GetTasksAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<EmployeeTimeLogDto>> GetTimeLogsAsync(Guid id, DateOnly? from, DateOnly? to, CancellationToken ct = default);
    Task<IReadOnlyList<EmployeeAssetDto>> GetAssetsAsync(Guid id, CancellationToken ct = default);
    Task<EmployeeCompensationDto> GetCompensationAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<EmployeeHistoryDto>> GetHistoryAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<EmployeeDocumentDto>> GetDocumentsAsync(Guid id, CancellationToken ct = default);
    Task<EmployeeDocumentDto> AddDocumentAsync(Guid id, AddEmployeeDocumentRequest request, CancellationToken ct = default);
    Task<EmployeeDocumentDto> UploadDocumentAsync(Guid id, UploadEmployeeDocumentCommand command, CancellationToken ct = default);
    Task<EmployeeDocumentFileDto> GetDocumentFileAsync(Guid documentId, CancellationToken ct = default);
    Task<EmployeeDocumentDto> VerifyDocumentAsync(Guid documentId, VerifyEmployeeDocumentRequest request, CancellationToken ct = default);
    Task<OperationResult> DeleteDocumentAsync(Guid documentId, CancellationToken ct = default);
    Task<EmergencyContactDto> UpsertEmergencyContactAsync(Guid id, UpsertEmergencyContactRequest request, CancellationToken ct = default);

    Task<PagedResult<EmployeeDraftDto>> GetDraftsAsync(PageQuery query, CancellationToken ct = default);
    Task<EmployeeDraftDto> GetDraftAsync(Guid id, CancellationToken ct = default);
    Task<EmployeeDraftDto> CreateDraftAsync(CreateEmployeeDraftRequest request, CancellationToken ct = default);
    Task<EmployeeDraftDto> UpdateDraftAsync(Guid id, UpdateEmployeeDraftRequest request, CancellationToken ct = default);
    Task<EmployeeDraftDto> SubmitDraftAsync(Guid id, CancellationToken ct = default);
    Task<EmployeeDraftDto> ReviewDraftAsync(Guid id, ReviewEmployeeDraftRequest request, CancellationToken ct = default);
    Task<OperationResult> DeleteDraftAsync(Guid id, CancellationToken ct = default);
}
