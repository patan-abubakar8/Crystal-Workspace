using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Domain.Common;

namespace CrystalSpace.Application.Interfaces.Services;

public interface IUnitOfService
{
    IAuthService Auth { get; }
    IUserService Users { get; }
    IPlatformService Platform { get; }
    ISupportService Support { get; }
    IEmployeeService Employees { get; }
    IOrganizationService Organization { get; }
    IAttendanceService Attendance { get; }
    ILeaveService Leaves { get; }
    IPayrollService Payroll { get; }
    IAssetService Assets { get; }
    IExpenseService Expenses { get; }
    IRecruitmentService Recruitment { get; }
    IProjectService Projects { get; }
    ICommunicationService Communication { get; }
    IDashboardService Dashboard { get; }
}
