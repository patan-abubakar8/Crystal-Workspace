using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using FluentValidation;

namespace CrystalSpace.Application.DTOs;



public sealed record AttendanceReportDto(
    DateOnly From,
    DateOnly To,
    int TotalRecords,
    int Present,
    int Late,
    int Absent,
    double AttendanceRate,
    IReadOnlyList<GroupCountDto> ByDepartment);



public sealed record DashboardStatsDto(
    int TotalEmployees,
    int ActiveEmployees,
    int NewHiresThisMonth,
    int Departments,
    int PresentToday,
    int AbsentToday,
    int OnLeaveToday,
    int PendingLeaveRequests,
    int PendingExpenses,
    decimal ExpenseAmountThisMonth,
    int PendingAssetRequests,
    int OpenJobPositions,
    int ApplicationsThisMonth,
    int ActiveProjects,
    int OpenTasks,
    int UnreadNotifications,
    IReadOnlyList<MonthlyPointDto> HeadcountTrend,
    IReadOnlyList<MonthlyPointDto> AttendanceTrend,
    IReadOnlyList<LeaveTypeBreakdownDto> LeaveBreakdown);



public sealed record ExpenseReportDto(
    DateOnly From,
    DateOnly To,
    decimal TotalSubmitted,
    decimal TotalApproved,
    decimal TotalReimbursed,
    IReadOnlyList<GroupAmountDto> ByCategory,
    IReadOnlyList<MonthlyAmountDto> Monthly);



public sealed record GroupAmountDto(string Label, decimal Amount, int Count);



public sealed record GroupCountDto(string Label, int Count);



public sealed record HeadcountReportDto(
    int Total,
    IReadOnlyList<GroupCountDto> ByDepartment,
    IReadOnlyList<GroupCountDto> ByDesignation,
    IReadOnlyList<GroupCountDto> ByStatus,
    IReadOnlyList<GroupCountDto> ByEmploymentType);



public sealed record LeaveReportDto(
    int Year,
    int Requests,
    int Approved,
    int Rejected,
    double TotalDaysApproved,
    IReadOnlyList<GroupCountDto> ByLeaveType);



public sealed record LeaveTypeBreakdownDto(string LeaveType, double Days);



public sealed record MonthlyAmountDto(string Label, decimal Amount);



public sealed record MonthlyPointDto(string Label, double Value);



public sealed record MyDashboardDto(
    int PendingLeaveRequests,
    double AvailableLeaveDays,
    int PendingExpenses,
    decimal ExpenseAmount,
    int OpenTasks,
    int UnreadNotifications,
    string? TodayStatus,
    DateTime? ClockIn,
    DateTime? ClockOut);



public sealed record PayrollReportDto(
    int Year,
    decimal TotalGross,
    decimal TotalNet,
    decimal TotalDeductions,
    IReadOnlyList<MonthlyAmountDto> MonthlyNet);



public sealed record ProjectReportDto(
    int Active,
    int Completed,
    int TotalTasks,
    int DoneTasks,
    double LoggedHours,
    double BillableHours);



public sealed record RecruitmentReportDto(
    int OpenJobs,
    int Applications,
    int Interviews,
    int Offers,
    int Hired,
    IReadOnlyList<GroupCountDto> Funnel);
