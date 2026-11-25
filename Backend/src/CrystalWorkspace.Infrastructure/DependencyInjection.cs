using CrystalWorkspace.Application.Interfaces;
using CrystalWorkspace.Application.Interfaces.Repositories;
using CrystalWorkspace.Infrastructure.Persistence;
using CrystalWorkspace.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CrystalWorkspace.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var useInMemory = bool.TryParse(configuration["UseInMemoryDatabase"], out var parsed) && parsed;
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (useInMemory || string.IsNullOrWhiteSpace(connectionString))
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase("CrystalWorkspaceDb"));
        }
        else
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString));
        }

        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IPlanRepository, PlanRepository>();
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<IOnboardingRequestRepository, OnboardingRequestRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
