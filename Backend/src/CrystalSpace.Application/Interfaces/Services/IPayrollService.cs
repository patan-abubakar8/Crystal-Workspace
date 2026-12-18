using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Domain.Common;

namespace CrystalSpace.Application.Interfaces.Services;

public interface IPayrollService
{
    Task<SalaryStructureDto?> GetStructureAsync(Guid employeeId, CancellationToken ct = default);
    Task<IReadOnlyList<SalaryStructureDto>> GetStructureHistoryAsync(Guid employeeId, CancellationToken ct = default);
    Task<SalaryStructureDto> UpsertStructureAsync(Guid employeeId, UpsertSalaryStructureRequest request, CancellationToken ct = default);
    Task<SalaryStructureDto> CreateRevisionAsync(Guid employeeId, UpsertSalaryStructureRequest request, CancellationToken ct = default);
    Task<SalaryStructureDto> UpdateRevisionAsync(Guid employeeId, Guid revisionId, UpsertSalaryStructureRequest request, CancellationToken ct = default);
    Task<OperationResult> DeleteRevisionAsync(Guid employeeId, Guid revisionId, CancellationToken ct = default);

    Task<PagedResult<PayrollRunDto>> GetRunsAsync(PageQuery query, CancellationToken ct = default);
    Task<PayrollRunDetailsDto> GetRunAsync(Guid id, CancellationToken ct = default);
    Task<PayrollRunDto> CreateRunAsync(CreatePayrollRunRequest request, CancellationToken ct = default);
    Task<PayrollRunDto> CalculateRunAsync(Guid id, CancellationToken ct = default);
    Task<PayrollRunDto> ApproveRunAsync(Guid id, CancellationToken ct = default);
    Task<PayrollRunDto> MarkRunPaidAsync(Guid id, CancellationToken ct = default);
    Task<OperationResult> DeleteRunAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<PayslipDto>> GetPayslipsAsync(Guid? employeeId, CancellationToken ct = default);
    Task<PayslipDto> GetPayslipAsync(Guid id, CancellationToken ct = default);
}
