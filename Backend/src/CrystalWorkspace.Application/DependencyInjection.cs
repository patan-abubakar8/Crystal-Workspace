using CrystalWorkspace.Application.Interfaces;
using CrystalWorkspace.Application.Interfaces.Services;
using CrystalWorkspace.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CrystalWorkspace.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPlanService, PlanService>();
        services.AddScoped<ITenantService, TenantService>();
        services.AddScoped<IOnboardingService, OnboardingService>();
        services.AddScoped<IUnitOfService, UnitOfService>();

        return services;
    }
}
