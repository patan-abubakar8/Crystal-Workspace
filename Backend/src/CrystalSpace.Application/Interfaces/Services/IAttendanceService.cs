using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Domain.Common;

namespace CrystalSpace.Application.Interfaces.Services;

public interface IAttendanceService
{
    Task<AttendanceRecordDto> PunchAsync(PunchRequest request, Guid? employeeId, CancellationToken ct = default);
    Task<AttendanceTodayDto> GetTodayAsync(Guid? employeeId, CancellationToken ct = default);
    Task<PagedResult<AttendanceRecordDto>> GetPagedAsync(AttendanceQuery query, CancellationToken ct = default);
    Task<AttendanceSummaryDto> GetSummaryAsync(Guid? employeeId, int year, int month, CancellationToken ct = default);
    Task<IReadOnlyList<AttendanceDayDto>> GetHeatmapAsync(Guid? employeeId, int year, CancellationToken ct = default);
    Task<OrgAttendanceOverviewDto> GetOrgOverviewAsync(DateOnly? date, CancellationToken ct = default);
    Task<AttendanceRecordDto> CorrectAsync(Guid recordId, CorrectAttendanceRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<AttendancePolicyDto>> GetPoliciesAsync(CancellationToken ct = default);
    Task<AttendancePolicyDto> GetPolicyAsync(Guid id, CancellationToken ct = default);
    Task<AttendancePolicyDto> CreatePolicyAsync(CreateAttendancePolicyRequest request, CancellationToken ct = default);
    Task<AttendancePolicyDto> UpdatePolicyAsync(Guid id, UpdateAttendancePolicyRequest request, CancellationToken ct = default);
    Task<OperationResult> DeletePolicyAsync(Guid id, CancellationToken ct = default);

    Task<PagedResult<RegularizationDto>> GetRegularizationsAsync(PageQuery query, RequestDecision? status, CancellationToken ct = default);
    Task<RegularizationDto> CreateRegularizationAsync(CreateRegularizationRequest request, CancellationToken ct = default);
    Task<RegularizationDto> ReviewRegularizationAsync(Guid id, ReviewRegularizationRequest request, CancellationToken ct = default);
}
