using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces;
using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Application.Interfaces.Services;
using CrystalSpace.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Application.Services;

public sealed class DashboardService(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock) : IDashboardService
{
    // ------------------------------------------------------------ stats

    public async Task<DashboardStatsDto> GetStatsAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var today = clock.Today;
        var monthStart = new DateOnly(today.Year, today.Month, 1);
        var trendStart = new DateOnly(today.Year, today.Month, 1).AddMonths(-5);

        var employees = unitOfWork.Analytics.Employees.Where(e => e.TenantId == tenantId);

        var totalEmployees = await employees.CountAsync(ct);
        var activeEmployees = await employees.CountAsync(
            e => e.Status == EmployeeStatus.Active || e.Status == EmployeeStatus.Probation, ct);
        var newHires = await employees.CountAsync(e => e.DateOfJoining >= ToUtcTimestamp(monthStart), ct);
        var departments = await unitOfWork.Analytics.Departments.CountAsync(d => d.TenantId == tenantId, ct);

        var todayAttendance = unitOfWork.Analytics.Attendance
            .Where(a => a.TenantId == tenantId && a.Date == today);

        var presentToday = await todayAttendance.CountAsync(a => a.ClockIn != null, ct);
        var lateToday = await todayAttendance.CountAsync(a => a.Status == AttendanceStatus.Late, ct);

        var onLeaveToday = await unitOfWork.Analytics.Leaves.CountAsync(
            l => l.TenantId == tenantId &&
                 l.Status == LeaveRequestStatus.Approved &&
                 l.StartDate <= today && l.EndDate >= today, ct);

        var pendingLeaves = await unitOfWork.Analytics.Leaves.CountAsync(
            l => l.TenantId == tenantId && l.Status == LeaveRequestStatus.Pending, ct);

        var pendingExpenses = await unitOfWork.Analytics.Expenses.CountAsync(
            e => e.TenantId == tenantId && e.Status == ExpenseStatus.Submitted, ct);

        var monthExpenses = await unitOfWork.Analytics.Expenses
            .Where(e => e.TenantId == tenantId &&
                        e.ExpenseDate >= monthStart &&
                        e.Status != ExpenseStatus.Draft &&
                        e.Status != ExpenseStatus.Rejected)
            .SumAsync(e => (decimal?)e.Amount, ct) ?? 0m;

        var pendingAssetRequests = await unitOfWork.Assets.Requests.CountAsync(
            r => r.TenantId == tenantId && r.Status == AssetRequestStatus.Pending, ct);

        var openJobs = await unitOfWork.Analytics.JobPostings.CountAsync(
            j => j.TenantId == tenantId && j.Status == JobPostingStatus.Published, ct);

        var applicationsThisMonth = await unitOfWork.Analytics.Applications.CountAsync(
            a => a.TenantId == tenantId && a.AppliedAt >= ToUtcTimestamp(monthStart), ct);

        var activeProjects = await unitOfWork.Analytics.Projects.CountAsync(
            p => p.TenantId == tenantId && p.Status == ProjectStatus.Active, ct);

        var openTasks = await unitOfWork.Analytics.Tasks.CountAsync(
            t => t.TenantId == tenantId && t.Status != TaskItemStatus.Done, ct);

        var userId = currentUser.UserId ?? Guid.Empty;
        var unreadNotifications = await unitOfWork.Communication.Notifications.CountAsync(
            n => n.TenantId == tenantId && (n.UserId == null || n.UserId == userId) && !n.IsRead, ct);

        var labels = Enumerable.Range(0, 6)
            .Select(offset => trendStart.AddMonths(offset))
            .ToList();

        var joinDates = await employees
            .Select(e => e.DateOfJoining)
            .ToListAsync(ct);

        var headcountTrend = labels
            .Select(label => new MonthlyPointDto(
                label.ToString("MMM yyyy"),
                joinDates.Count(d => d < ToUtcTimestamp(label.AddMonths(1)))))
            .ToList();

        var attendanceDates = await unitOfWork.Analytics.Attendance
            .Where(a => a.TenantId == tenantId &&
                        a.Date >= trendStart &&
                        a.ClockIn != null)
            .Select(a => a.Date)
            .ToListAsync(ct);

        var attendanceTrend = labels
            .Select(label => new MonthlyPointDto(
                label.ToString("MMM yyyy"),
                attendanceDates.Count(d => d.Year == label.Year && d.Month == label.Month)))
            .ToList();

        var leaveBreakdownRaw = await unitOfWork.Analytics.Leaves
            .Where(l => l.TenantId == tenantId &&
                        l.Status == LeaveRequestStatus.Approved &&
                        l.StartDate.Year == today.Year)
            .Include(l => l.LeaveType)
            .Select(l => new { Type = l.LeaveType!.Name, l.TotalDays })
            .ToListAsync(ct);

        var leaveBreakdown = leaveBreakdownRaw
            .GroupBy(l => l.Type)
            .Select(g => new LeaveTypeBreakdownDto(g.Key, g.Sum(x => x.TotalDays)))
            .OrderByDescending(g => g.Days)
            .ToList();

        return new DashboardStatsDto(
            totalEmployees,
            activeEmployees,
            newHires,
            departments,
            presentToday,
            Math.Max(0, activeEmployees - presentToday - onLeaveToday - lateToday),
            onLeaveToday,
            pendingLeaves,
            pendingExpenses,
            monthExpenses,
            pendingAssetRequests,
            openJobs,
            applicationsThisMonth,
            activeProjects,
            openTasks,
            unreadNotifications,
            headcountTrend,
            attendanceTrend,
            leaveBreakdown);
    }

    public async Task<MyDashboardDto> GetMineAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var userId = currentUser.RequireUserId();
        var today = clock.Today;
        var year = today.Year;

        var employee = await unitOfWork.Organization.GetByUserIdAsync(userId, ct);
        if (employee is null)
        {
            return new MyDashboardDto(0, 0, 0, 0m, 0, 0, null, null, null);
        }

        var pendingLeaves = await unitOfWork.Analytics.Leaves.CountAsync(
            l => l.TenantId == tenantId &&
                 l.EmployeeId == employee.Id &&
                 l.Status == LeaveRequestStatus.Pending, ct);

        var balances = await unitOfWork.Leaves.Balances.Query()
            .Where(b => b.TenantId == tenantId && b.EmployeeId == employee.Id && b.Year == year)
            .ToListAsync(ct);

        var availableDays = balances.Sum(b => b.AvailableDays);

        var pendingExpenses = await unitOfWork.Analytics.Expenses.CountAsync(
            e => e.TenantId == tenantId &&
                 e.EmployeeId == employee.Id &&
                 (e.Status == ExpenseStatus.Draft || e.Status == ExpenseStatus.Submitted), ct);

        var expenseAmount = await unitOfWork.Analytics.Expenses
            .Where(e => e.TenantId == tenantId &&
                        e.EmployeeId == employee.Id &&
                        e.Status != ExpenseStatus.Rejected)
            .SumAsync(e => (decimal?)e.Amount, ct) ?? 0m;

        var openTasks = await unitOfWork.Analytics.Tasks.CountAsync(
            t => t.TenantId == tenantId &&
                 t.AssignedToEmployeeId == employee.Id &&
                 t.Status != TaskItemStatus.Done, ct);

        var unread = await unitOfWork.Communication.Notifications.CountAsync(
            n => n.TenantId == tenantId &&
                 (n.UserId == null || n.UserId == userId) &&
                 !n.IsRead, ct);

        var record = await unitOfWork.Attendance.GetForDayAsync(employee.Id, today, ct);

        return new MyDashboardDto(
            pendingLeaves,
            Math.Round(availableDays, 2),
            pendingExpenses,
            expenseAmount,
            openTasks,
            unread,
            record?.Status.ToString(),
            record?.ClockIn,
            record?.ClockOut);
    }

    // ------------------------------------------------------------ reports

    public async Task<HeadcountReportDto> GetHeadcountReportAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var employees = await unitOfWork.Analytics.Employees
            .Where(e => e.TenantId == tenantId)
            .Include(e => e.Department)
            .Include(e => e.Designation)
            .ToListAsync(ct);

        return new HeadcountReportDto(
            employees.Count,
            GroupCount(employees, e => e.Department?.Name ?? "Unassigned"),
            GroupCount(employees, e => e.Designation?.Title ?? "Unassigned"),
            GroupCount(employees, e => e.Status.ToString()),
            GroupCount(employees, e => e.EmploymentType.ToString()));
    }

    public async Task<AttendanceReportDto> GetAttendanceReportAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var records = await unitOfWork.Analytics.Attendance
            .Where(a => a.TenantId == tenantId && a.Date >= from && a.Date <= to)
            .Include(a => a.Employee!).ThenInclude(e => e.Department)
            .ToListAsync(ct);

        var present = records.Count(r => r.Status is AttendanceStatus.Present or AttendanceStatus.Remote or AttendanceStatus.HalfDay);
        var late = records.Count(r => r.Status == AttendanceStatus.Late);
        var absent = records.Count(r => r.Status == AttendanceStatus.Absent);
        var total = records.Count;

        return new AttendanceReportDto(
            from,
            to,
            total,
            present,
            late,
            absent,
            total == 0 ? 0 : Math.Round((present + late) * 100d / total, 2),
            GroupCount(records, r => r.Employee?.Department?.Name ?? "Unassigned"));
    }

    public async Task<LeaveReportDto> GetLeaveReportAsync(int year, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var targetYear = year <= 0 ? clock.Today.Year : year;

        var leaves = await unitOfWork.Analytics.Leaves
            .Where(l => l.TenantId == tenantId && l.StartDate.Year == targetYear)
            .Include(l => l.LeaveType)
            .ToListAsync(ct);

        var approved = leaves.Where(l => l.Status == LeaveRequestStatus.Approved).ToList();

        return new LeaveReportDto(
            targetYear,
            leaves.Count,
            approved.Count,
            leaves.Count(l => l.Status == LeaveRequestStatus.Rejected),
            approved.Sum(l => l.TotalDays),
            GroupCount(approved, l => l.LeaveType?.Name ?? "Unknown"));
    }

    public async Task<ExpenseReportDto> GetExpenseReportAsync(DateOnly from, DateOnly to, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var expenses = await unitOfWork.Analytics.Expenses
            .Where(e => e.TenantId == tenantId && e.ExpenseDate >= from && e.ExpenseDate <= to)
            .Include(e => e.Category)
            .ToListAsync(ct);

        var submitted = expenses.Where(e => e.Status != ExpenseStatus.Draft).Sum(e => e.Amount);
        var approved = expenses.Where(e => e.Status is ExpenseStatus.Approved or ExpenseStatus.Reimbursed).Sum(e => e.Amount);
        var reimbursed = expenses.Where(e => e.Status == ExpenseStatus.Reimbursed).Sum(e => e.Amount);

        var byCategory = expenses
            .GroupBy(e => e.Category?.Name ?? "Uncategorised")
            .Select(g => new GroupAmountDto(g.Key, g.Sum(e => e.Amount), g.Count()))
            .OrderByDescending(g => g.Amount)
            .ToList();

        var monthly = expenses
            .GroupBy(e => new DateOnly(e.ExpenseDate.Year, e.ExpenseDate.Month, 1))
            .OrderBy(g => g.Key)
            .Select(g => new MonthlyAmountDto(g.Key.ToString("MMM yyyy"), g.Sum(e => e.Amount)))
            .ToList();

        return new ExpenseReportDto(from, to, submitted, approved, reimbursed, byCategory, monthly);
    }

    public async Task<PayrollReportDto> GetPayrollReportAsync(int year, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var targetYear = year <= 0 ? clock.Today.Year : year;

        var runs = await unitOfWork.Analytics.PayrollRuns
            .Where(r => r.TenantId == tenantId && r.Year == targetYear && r.Status != PayrollRunStatus.Cancelled)
            .OrderBy(r => r.Month)
            .ToListAsync(ct);

        return new PayrollReportDto(
            targetYear,
            runs.Sum(r => r.TotalGross),
            runs.Sum(r => r.TotalNet),
            runs.Sum(r => r.TotalDeductions),
            runs.Select(r => new MonthlyAmountDto(
                new DateOnly(r.Year, r.Month, 1).ToString("MMM yyyy"), r.TotalNet)).ToList());
    }

    public async Task<RecruitmentReportDto> GetRecruitmentReportAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var openJobs = await unitOfWork.Analytics.JobPostings.CountAsync(
            j => j.TenantId == tenantId && j.Status == JobPostingStatus.Published, ct);

        var applications = await unitOfWork.Analytics.Applications
            .Where(a => a.TenantId == tenantId)
            .ToListAsync(ct);

        var interviews = await unitOfWork.Recruitment.Interviews.CountAsync(i => i.TenantId == tenantId, ct);
        var offers = await unitOfWork.Recruitment.Offers.CountAsync(o => o.TenantId == tenantId, ct);

        return new RecruitmentReportDto(
            openJobs,
            applications.Count,
            interviews,
            offers,
            applications.Count(a => a.Stage == ApplicationStage.Hired),
            GroupCount(applications, a => a.Stage.ToString()));
    }

    public async Task<ProjectReportDto> GetProjectReportAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var projects = await unitOfWork.Analytics.Projects
            .Where(p => p.TenantId == tenantId)
            .Select(p => p.Status)
            .ToListAsync(ct);

        var tasks = await unitOfWork.Analytics.Tasks
            .Where(t => t.TenantId == tenantId)
            .Select(t => t.Status)
            .ToListAsync(ct);

        var logs = await unitOfWork.Projects.TimeLogs.Query()
            .Where(l => l.TenantId == tenantId)
            .Select(l => new { l.Hours, l.Billable })
            .ToListAsync(ct);

        return new ProjectReportDto(
            projects.Count(s => s == ProjectStatus.Active),
            projects.Count(s => s == ProjectStatus.Completed),
            tasks.Count,
            tasks.Count(s => s == TaskItemStatus.Done),
            Math.Round(logs.Sum(l => l.Hours), 2),
            Math.Round(logs.Where(l => l.Billable).Sum(l => l.Hours), 2));
    }

    // ------------------------------------------------------------ helpers

    /// <summary>Npgsql only accepts UTC timestamps for <c>timestamp with time zone</c>.</summary>
    private static DateTime ToUtcTimestamp(DateOnly date) =>
        DateTime.SpecifyKind(date.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);

    private static IReadOnlyList<GroupCountDto> GroupCount<T>(
        IEnumerable<T> source, Func<T, string> selector) =>
        source
            .GroupBy(selector)
            .Select(g => new GroupCountDto(g.Key, g.Count()))
            .OrderByDescending(g => g.Count)
            .ToList();
}
