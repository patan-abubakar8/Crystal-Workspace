using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Infrastructure.Repositories;

/// <summary>
/// Read-only projections for dashboards and reports. Queries are untracked so
/// reporting never affects the unit of work.
/// </summary>
public sealed class AnalyticsRepository(ApplicationDbContext context) : IAnalyticsRepository
{
    public IQueryable<Employee> Employees => context.Employees.AsNoTracking();
    public IQueryable<Department> Departments => context.Departments.AsNoTracking();
    public IQueryable<AttendanceRecord> Attendance => context.AttendanceRecords.AsNoTracking();
    public IQueryable<LeaveRequest> Leaves => context.LeaveRequests.AsNoTracking();
    public IQueryable<Expense> Expenses => context.Expenses.AsNoTracking();
    public IQueryable<Asset> Assets => context.Assets.AsNoTracking();
    public IQueryable<JobApplication> Applications => context.JobApplications.AsNoTracking();
    public IQueryable<JobPosting> JobPostings => context.JobPostings.AsNoTracking();
    public IQueryable<Payslip> Payslips => context.Payslips.AsNoTracking();
    public IQueryable<PayrollRun> PayrollRuns => context.PayrollRuns.AsNoTracking();
    public IQueryable<TaskItem> Tasks => context.TaskItems.AsNoTracking();
    public IQueryable<Project> Projects => context.Projects.AsNoTracking();
}
