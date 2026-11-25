using CrystalWorkspace.Application.Interfaces.Repositories;

namespace CrystalWorkspace.Application.Interfaces;

/// <summary>
/// Coordinates persistence and transaction boundaries across repositories.
/// </summary>
public interface IUnitOfWork : IAsyncDisposable, IDisposable
{
    IPlanRepository Plans { get; }
    ITenantRepository Tenants { get; }
    IOnboardingRequestRepository OnboardingRequests { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
