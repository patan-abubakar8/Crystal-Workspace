using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Domain.Common;

namespace CrystalSpace.Application.Interfaces.Services;

public interface IDashboardService
{
    Task<DashboardStatsDto> GetStatsAsync(CancellationToken ct = default);
    Task<MyDashboardDto> GetMineAsync(CancellationToken ct = default);
    Task<HeadcountReportDto> GetHeadcountReportAsync(CancellationToken ct = default);
    Task<AttendanceReportDto> GetAttendanceReportAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
    Task<LeaveReportDto> GetLeaveReportAsync(int year, CancellationToken ct = default);
    Task<ExpenseReportDto> GetExpenseReportAsync(DateOnly from, DateOnly to, CancellationToken ct = default);
    Task<PayrollReportDto> GetPayrollReportAsync(int year, CancellationToken ct = default);
    Task<RecruitmentReportDto> GetRecruitmentReportAsync(CancellationToken ct = default);
    Task<ProjectReportDto> GetProjectReportAsync(CancellationToken ct = default);
}
