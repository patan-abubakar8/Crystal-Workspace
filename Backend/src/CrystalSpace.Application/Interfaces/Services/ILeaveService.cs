using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Domain.Common;

namespace CrystalSpace.Application.Interfaces.Services;

public interface ILeaveService
{
    Task<IReadOnlyList<LeaveTypeDto>> GetTypesAsync(CancellationToken ct = default);
    Task<LeaveTypeDto> GetTypeAsync(Guid id, CancellationToken ct = default);
    Task<LeaveTypeDto> CreateTypeAsync(CreateLeaveTypeRequest request, CancellationToken ct = default);
    Task<LeaveTypeDto> UpdateTypeAsync(Guid id, UpdateLeaveTypeRequest request, CancellationToken ct = default);
    Task<OperationResult> DeleteTypeAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<LeavePolicyDto>> GetPoliciesAsync(CancellationToken ct = default);
    Task<LeavePolicyDto> CreatePolicyAsync(CreateLeavePolicyRequest request, CancellationToken ct = default);
    Task<LeavePolicyDto> UpdatePolicyAsync(Guid id, UpdateLeavePolicyRequest request, CancellationToken ct = default);
    Task<OperationResult> DeletePolicyAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<LeaveBalanceDto>> GetBalancesAsync(Guid? employeeId, int? year, CancellationToken ct = default);
    Task<LeaveBalanceDto> AllocateBalanceAsync(AllocateLeaveBalanceRequest request, CancellationToken ct = default);

    Task<LeaveRequestDto> ApplyAsync(ApplyLeaveRequest request, Guid? employeeId, CancellationToken ct = default);
    Task<IReadOnlyList<LeaveRequestDto>> GetMyAsync(Guid? employeeId, int? year, CancellationToken ct = default);
    Task<PagedResult<LeaveRequestDto>> GetPagedAsync(LeaveQuery query, CancellationToken ct = default);
    Task<LeaveRequestDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<LeaveRequestDto> ReviewAsync(Guid id, ReviewLeaveRequest request, CancellationToken ct = default);
    Task<LeaveRequestDto> CancelAsync(Guid id, CancellationToken ct = default);
}
