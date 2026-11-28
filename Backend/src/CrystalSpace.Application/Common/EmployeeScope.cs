using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Interfaces;
using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Domain.Common;

namespace CrystalSpace.Application.Common;

public static class TenantScope
{
    /// <summary>Restricts a query to the caller's tenant workspace.</summary>
    public static IQueryable<T> ForTenant<T>(this IQueryable<T> query, Guid tenantId)
        where T : ITenantScoped =>
        query.Where(entity => entity.TenantId == tenantId);
}

public static class EmployeeScope
{
    /// <summary>
    /// Resolves the employee a request applies to. Callers with an explicit employee
    /// id may act on that record; otherwise the employee linked to the signed-in user
    /// is resolved.
    /// </summary>
    public static async Task<Guid> ResolveEmployeeAsync(
        this IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        Guid? employeeId,
        CancellationToken cancellationToken = default)
    {
        if (employeeId is { } explicitId && explicitId != Guid.Empty)
        {
            var exists = await unitOfWork.Organization.ExistsAsync(
                employee => employee.Id == explicitId && employee.TenantId == currentUser.RequireTenantId(),
                cancellationToken);

            if (!exists)
                throw new NotFoundException($"Employee '{explicitId}' was not found in this workspace");

            return explicitId;
        }

        var userId = currentUser.RequireUserId();
        var employee = await unitOfWork.Organization.GetByUserIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException(
                "No employee profile is linked to this account. Provide an employeeId explicitly.");

        return employee.Id;
    }
}
