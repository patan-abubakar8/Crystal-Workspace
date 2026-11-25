using CrystalWorkspace.Application.Interfaces;
using CrystalWorkspace.Application.Interfaces.Repositories;
using CrystalWorkspace.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace CrystalWorkspace.Infrastructure.Persistence;

/// <summary>
/// Coordinates database persistence and explicit transactions across all repositories.
/// </summary>
public sealed class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    private IPlanRepository? _plans;
    private ITenantRepository? _tenants;
    private IOnboardingRequestRepository? _onboardingRequests;
    private IDbContextTransaction? _currentTransaction;

    public IPlanRepository Plans =>
        _plans ??= new PlanRepository(context);

    public ITenantRepository Tenants =>
        _tenants ??= new TenantRepository(context);

    public IOnboardingRequestRepository OnboardingRequests =>
        _onboardingRequests ??= new OnboardingRequestRepository(context);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is not null)
            return;

        _currentTransaction = await context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is null)
            return;

        try
        {
            await context.SaveChangesAsync(cancellationToken);
            await _currentTransaction.CommitAsync(cancellationToken);
        }
        finally
        {
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is null)
            return;

        try
        {
            await _currentTransaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
    }

    public void Dispose()
    {
        _currentTransaction?.Dispose();
        _currentTransaction = null;
        context.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        if (_currentTransaction is not null)
        {
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }

        await context.DisposeAsync();
    }
}
