using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;

namespace CrystalSpace.Application.Interfaces.Services;

public interface IDepartmentService
{
    Task<PagedResult<DepartmentListItemDto>> GetPagedAsync(DepartmentQuery query, CancellationToken ct = default);
    Task<DepartmentDetailDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<DepartmentDashboardDto> GetDashboardAsync(CancellationToken ct = default);
    Task<IReadOnlyList<DepartmentNodeDto>> GetHierarchyAsync(CancellationToken ct = default);
    Task<IReadOnlyList<DepartmentListItemDto>> GetChildrenAsync(Guid id, CancellationToken ct = default);
    Task<string> GetNextCodeAsync(CancellationToken ct = default);

    Task<DepartmentDetailDto> CreateAsync(CreateDepartmentRequest request, CancellationToken ct = default);
    Task<DepartmentDetailDto> UpdateAsync(Guid id, UpdateDepartmentRequest request, CancellationToken ct = default);
    Task<DepartmentDetailDto> ChangeStatusAsync(Guid id, ChangeDepartmentStatusRequest request, CancellationToken ct = default);
    Task<DepartmentDetailDto> ArchiveAsync(Guid id, ArchiveDepartmentRequest request, CancellationToken ct = default);
    Task<DepartmentDetailDto> RestoreAsync(Guid id, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(Guid id, CancellationToken ct = default);
    Task<DepartmentDetailDto> AssignLeadershipAsync(
        Guid id, AssignDepartmentLeadershipRequest request, CancellationToken ct = default);

    Task<PagedResult<EmployeeDirectoryItemDto>> GetEmployeesAsync(
        Guid id, DepartmentEmployeeQuery query, CancellationToken ct = default);
    Task<DepartmentAssignmentResultDto> AssignEmployeesAsync(
        Guid id, AssignDepartmentEmployeesRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<DepartmentActivityDto>> GetActivityAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<DepartmentTransferDto>> GetTransfersAsync(
        Guid? departmentId, CancellationToken ct = default);
    Task<byte[]> ExportCsvAsync(DepartmentQuery query, CancellationToken ct = default);
}
