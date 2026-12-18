using CrystalSpace.Application.Common;
using CrystalSpace.Application.Interfaces;
using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Application.Services;

/// <summary>
/// Single implementation of the employee visibility rule: sensitive records are
/// visible to platform administrators, holders of <c>employees.create</c> or
/// <c>employees.update</c>, the employee themselves, their direct manager and their
/// department manager. Shared by every service that reads employee-owned data.
/// </summary>
public sealed class EmployeeAccessGuard(IUnitOfWork unitOfWork, ICurrentUser currentUser)
{
    public Task<Employee?> GetCurrentEmployeeAsync(CancellationToken ct = default) =>
        currentUser.UserId is { } userId
            ? unitOfWork.Organization.GetByUserIdAsync(userId, ct)
            : Task.FromResult<Employee?>(null);

    public async Task<bool> CanViewSensitiveAsync(
        Employee employee, Employee? currentEmployee, CancellationToken ct = default)
    {
        if (currentUser.IsPlatformAdmin)
            return true;

        if (currentUser.HasPermission(PermissionCatalog.EmployeesCreate) ||
            currentUser.HasPermission(PermissionCatalog.EmployeesUpdate))
            return true;

        var me = currentEmployee ?? await GetCurrentEmployeeAsync(ct);
        if (me is null)
            return false;

        if (me.Id == employee.Id)
            return true;

        if (employee.ManagerId == me.Id)
            return true;

        return await unitOfWork.Organization.Departments.ExistsAsync(
            department => department.Id == employee.DepartmentId &&
                          department.ManagerEmployeeId == me.Id &&
                          department.TenantId == employee.TenantId,
            ct);
    }

    public async Task EnsureCanViewSensitiveAsync(Employee employee, CancellationToken ct = default)
    {
        var currentEmployee = await GetCurrentEmployeeAsync(ct);
        if (!await CanViewSensitiveAsync(employee, currentEmployee, ct))
            throw new ForbiddenException("You do not have access to this employee's private information");
    }

    public async Task EnsureCanViewSensitiveAsync(Guid employeeId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var employee = await unitOfWork.Organization.Query()
            .FirstOrDefaultAsync(item => item.Id == employeeId && item.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Employee not found");

        await EnsureCanViewSensitiveAsync(employee, ct);
    }
}
