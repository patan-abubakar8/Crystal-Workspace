using CrystalSpace.Domain.Enums;
using System.Linq.Expressions;
using CrystalSpace.Domain.Common;

namespace CrystalSpace.Application.Interfaces.Persistence;

/// <summary>
/// Generic persistence contract. Repositories expose composable queries so services
/// can build projections without leaking a DbContext into the application layer.
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    IQueryable<T> Query(bool asNoTracking = true);
    Task<T?> FindAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default);
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);
    void Update(T entity);
    void Remove(T entity);
    void RemoveRange(IEnumerable<T> entities);
}
