using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Domain.Common;

namespace CrystalSpace.Application.Interfaces.Services;

public interface IOrganizationService
{
    Task<IReadOnlyList<DepartmentDto>> GetDepartmentsAsync(CancellationToken ct = default);
    Task<DepartmentDto> GetDepartmentAsync(Guid id, CancellationToken ct = default);
    Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentRequest request, CancellationToken ct = default);
    Task<DepartmentDto> UpdateDepartmentAsync(Guid id, UpdateDepartmentRequest request, CancellationToken ct = default);
    Task<OperationResult> DeleteDepartmentAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<DesignationDto>> GetDesignationsAsync(CancellationToken ct = default);
    Task<DesignationDto> GetDesignationAsync(Guid id, CancellationToken ct = default);
    Task<DesignationDto> CreateDesignationAsync(CreateDesignationRequest request, CancellationToken ct = default);
    Task<DesignationDto> UpdateDesignationAsync(Guid id, UpdateDesignationRequest request, CancellationToken ct = default);
    Task<OperationResult> DeleteDesignationAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<OrganizationalUnitDto>> GetUnitsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<OrganizationalUnitNodeDto>> GetUnitTreeAsync(CancellationToken ct = default);
    Task<IReadOnlyList<OrganizationalUnitDto>> SearchUnitsAsync(string query, CancellationToken ct = default);
    Task<OrganizationalUnitDto> GetUnitAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<OrganizationalUnitDto>> GetUnitChildrenAsync(Guid id, CancellationToken ct = default);
    Task<OrganizationalUnitDto> CreateUnitAsync(CreateOrganizationalUnitRequest request, CancellationToken ct = default);
    Task<OrganizationalUnitDto> UpdateUnitAsync(Guid id, UpdateOrganizationalUnitRequest request, CancellationToken ct = default);
    Task<OperationResult> ArchiveUnitAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<EmployeeAssignmentDto>> GetAssignmentsAsync(Guid? unitId = null, CancellationToken ct = default);
    Task<EmployeeAssignmentDto> CreateAssignmentAsync(CreateEmployeeAssignmentRequest request, CancellationToken ct = default);
    Task<OperationResult> TransferEmployeeAsync(Guid employeeId, Guid unitId, CancellationToken ct = default);
    Task<OperationResult> RemoveAssignmentAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<ReportingRelationshipDto>> GetReportingAsync(CancellationToken ct = default);
    Task<ReportingRelationshipDto> SetReportingAsync(SetReportingRelationshipRequest request, CancellationToken ct = default);
    Task<OperationResult> RemoveReportingAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<EmployeeHistoryDto>> GetEmployeeHistoryAsync(Guid employeeId, CancellationToken ct = default);
    Task<IReadOnlyList<EmployeeHistoryDto>> GetRecentHistoryAsync(int take = 25, CancellationToken ct = default);
}
