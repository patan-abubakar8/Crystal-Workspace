using CrystalSpace.Application.Interfaces;
using CrystalSpace.Application.Interfaces.Services;
using CrystalSpace.Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CrystalSpace.Application;

/// <summary>
/// Composition root for the application layer. Service implementations live in
/// <c>Services/</c>; <c>Features/</c> is reserved for per-feature use cases
/// (request/handler/validator/response sets) that orchestrate those services.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IPlatformService, PlatformService>();
        services.AddScoped<ISupportService, SupportService>();
        services.AddScoped<EmployeeAccessGuard>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IEmployeeChecklistService, EmployeeChecklistService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<ITeamService, TeamService>();
        services.AddScoped<IOrganizationService, OrganizationService>();
        services.AddScoped<IAttendanceService, AttendanceService>();
        services.AddScoped<ILeaveService, LeaveService>();
        services.AddScoped<IPayrollService, PayrollService>();
        services.AddScoped<IAssetService, AssetService>();
        services.AddScoped<IExpenseService, ExpenseService>();
        services.AddScoped<IRecruitmentService, RecruitmentService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<ICommunicationService, CommunicationService>();
        services.AddScoped<IDashboardService, DashboardService>();

        services.AddScoped<IUnitOfService, UnitOfService>();

        return services;
    }
}
