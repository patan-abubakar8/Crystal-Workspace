using CrystalWorkspace.Application.Interfaces;
using CrystalWorkspace.Application.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CrystalWorkspace.Application.Services;

/// <summary>
/// Unit of Service implementation that resolves application services lazily from the DI scope.
/// </summary>
public sealed class UnitOfService(IServiceProvider serviceProvider) : IUnitOfService
{
    private IPlanService? _plans;
    private ITenantService? _tenants;
    private IOnboardingService? _onboarding;

    public IPlanService Plans =>
        _plans ??= serviceProvider.GetRequiredService<IPlanService>();

    public ITenantService Tenants =>
        _tenants ??= serviceProvider.GetRequiredService<ITenantService>();

    public IOnboardingService Onboarding =>
        _onboarding ??= serviceProvider.GetRequiredService<IOnboardingService>();
}
