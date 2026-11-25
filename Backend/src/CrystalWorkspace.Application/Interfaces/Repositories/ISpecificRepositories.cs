using CrystalWorkspace.Domain.Entities;

namespace CrystalWorkspace.Application.Interfaces.Repositories;

public interface IPlanRepository : IGenericRepository<Plan>
{
    Task<IReadOnlyList<Plan>> GetActiveOrderedAsync(CancellationToken cancellationToken = default);
    Task<Plan?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
}

public interface ITenantRepository : IGenericRepository<Tenant>
{
    Task<Tenant?> GetBySlugWithPlanAsync(string slug, CancellationToken cancellationToken = default);
    Task<Tenant?> GetByIdWithPlanAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Tenant>> GetAllWithPlansAsync(CancellationToken cancellationToken = default);
}

public interface IOnboardingRequestRepository : IGenericRepository<OnboardingRequest>
{
    Task<IReadOnlyList<OnboardingRequest>> GetRecentAsync(int count, CancellationToken cancellationToken = default);
}
