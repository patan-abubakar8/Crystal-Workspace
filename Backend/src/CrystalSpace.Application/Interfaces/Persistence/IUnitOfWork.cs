namespace CrystalSpace.Application.Interfaces.Persistence;

/// <summary>
/// Unit of Work: one transactional boundary over every module repository.
/// Call <see cref="SaveChangesAsync"/> once per request/use case.
/// </summary>
public interface IUnitOfWork : IAsyncDisposable, IDisposable
{
    IIdentityRepository Identity { get; }
    IPlatformRepository Platform { get; }
    IOrganizationRepository Organization { get; }
    IAttendanceRepository Attendance { get; }
    ILeaveRepository Leaves { get; }
    IPayrollRepository Payroll { get; }
    IAssetRepository Assets { get; }
    IExpenseRepository Expenses { get; }
    IRecruitmentRepository Recruitment { get; }
    IProjectRepository Projects { get; }
    ICommunicationRepository Communication { get; }
    IAnalyticsRepository Analytics { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitAsync(CancellationToken cancellationToken = default);
    Task RollbackAsync(CancellationToken cancellationToken = default);
}
