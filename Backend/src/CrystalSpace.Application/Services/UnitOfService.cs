using CrystalSpace.Application.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CrystalSpace.Application.Services;

/// <summary>
/// Aggregates every application service behind one injected contract so the
/// presentation layer depends on a single entry point.
/// </summary>
public sealed class UnitOfService(IServiceProvider serviceProvider) : IUnitOfService
{
    public IAuthService Auth => serviceProvider.GetRequiredService<IAuthService>();
    public IUserService Users => serviceProvider.GetRequiredService<IUserService>();
    public IPlatformService Platform => serviceProvider.GetRequiredService<IPlatformService>();
    public ISupportService Support => serviceProvider.GetRequiredService<ISupportService>();
    public IEmployeeService Employees => serviceProvider.GetRequiredService<IEmployeeService>();
    public IEmployeeChecklistService EmployeeChecklists => serviceProvider.GetRequiredService<IEmployeeChecklistService>();
    public IOrganizationService Organization => serviceProvider.GetRequiredService<IOrganizationService>();
    public IDepartmentService Departments => serviceProvider.GetRequiredService<IDepartmentService>();
    public ITeamService Teams => serviceProvider.GetRequiredService<ITeamService>();
    public IAttendanceService Attendance => serviceProvider.GetRequiredService<IAttendanceService>();
    public ILeaveService Leaves => serviceProvider.GetRequiredService<ILeaveService>();
    public IPayrollService Payroll => serviceProvider.GetRequiredService<IPayrollService>();
    public IAssetService Assets => serviceProvider.GetRequiredService<IAssetService>();
    public IExpenseService Expenses => serviceProvider.GetRequiredService<IExpenseService>();
    public IRecruitmentService Recruitment => serviceProvider.GetRequiredService<IRecruitmentService>();
    public IProjectService Projects => serviceProvider.GetRequiredService<IProjectService>();
    public ICommunicationService Communication => serviceProvider.GetRequiredService<ICommunicationService>();
    public IDashboardService Dashboard => serviceProvider.GetRequiredService<IDashboardService>();
}
