using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Domain.Common;

namespace CrystalSpace.Application.Interfaces.Services;

public interface IEmployeeService
{
    Task<PagedResult<EmployeeDto>> GetPagedAsync(EmployeeQuery query, CancellationToken ct = default);
    Task<EmployeeDetailsDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<EmployeeDto> CreateAsync(CreateEmployeeRequest request, CancellationToken ct = default);
    Task<EmployeeDto> UpdateAsync(Guid id, UpdateEmployeeRequest request, CancellationToken ct = default);
    Task<EmployeeDto> ChangeStatusAsync(Guid id, ChangeEmployeeStatusRequest request, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<EmployeeHistoryDto>> GetHistoryAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<EmployeeDocumentDto>> GetDocumentsAsync(Guid id, CancellationToken ct = default);
    Task<EmployeeDocumentDto> AddDocumentAsync(Guid id, AddEmployeeDocumentRequest request, CancellationToken ct = default);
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
