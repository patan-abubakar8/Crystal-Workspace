using CrystalWorkspace.Application.Interfaces.Services;

namespace CrystalWorkspace.Application.Interfaces;

/// <summary>
/// Unit of Service — aggregates all application services behind a single cohesive facade
/// for presentation controllers while preserving loose coupling via interfaces.
/// </summary>
public interface IUnitOfService
{
    IPlanService Plans { get; }
    ITenantService Tenants { get; }
    IOnboardingService Onboarding { get; }
}
