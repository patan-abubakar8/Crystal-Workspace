using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Storage;

namespace CrystalSpace.Infrastructure.Repositories;

/// <summary>
/// One transactional boundary per request. Every module repository shares the
/// same change tracker, so a single <see cref="SaveChangesAsync"/> commits the
/// whole use case atomically.
/// </summary>
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Identity = new IdentityRepository(context);
        Platform = new PlatformRepository(context);
        Organization = new OrganizationRepository(context);
        Attendance = new AttendanceRepository(context);
        Leaves = new LeaveRepository(context);
        Payroll = new PayrollRepository(context);
        Assets = new AssetRepository(context);
        Expenses = new ExpenseRepository(context);
        Recruitment = new RecruitmentRepository(context);
        Projects = new ProjectRepository(context);
        Communication = new CommunicationRepository(context);
        Analytics = new AnalyticsRepository(context);
    }

    public IIdentityRepository Identity { get; }
    public IPlatformRepository Platform { get; }
    public IOrganizationRepository Organization { get; }
    public IAttendanceRepository Attendance { get; }
    public ILeaveRepository Leaves { get; }
    public IPayrollRepository Payroll { get; }
    public IAssetRepository Assets { get; }
    public IExpenseRepository Expenses { get; }
    public IRecruitmentRepository Recruitment { get; }
    public IProjectRepository Projects { get; }
    public ICommunicationRepository Communication { get; }
    public IAnalyticsRepository Analytics { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction ??= await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
        {
            await _context.SaveChangesAsync(cancellationToken);
            return;
        }

        await _context.SaveChangesAsync(cancellationToken);
        await _transaction.CommitAsync(cancellationToken);
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
            return;

        await _transaction.RollbackAsync(cancellationToken);
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        if (_transaction is not null)
            await _transaction.DisposeAsync();

        await _context.DisposeAsync();
    }
}
