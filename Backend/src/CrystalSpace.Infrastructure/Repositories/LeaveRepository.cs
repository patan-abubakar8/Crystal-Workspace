using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Infrastructure.Repositories;

/// <summary>Leave module: types, policies, balances and requests.</summary>
public sealed class LeaveRepository(ApplicationDbContext context)
    : Repository<LeaveRequest>(context), ILeaveRepository
{
    public IRepository<LeaveType> Types { get; } = new Repository<LeaveType>(context);
    public IRepository<LeavePolicy> Policies { get; } = new Repository<LeavePolicy>(context);
    public IRepository<LeavePolicyAssignment> PolicyAssignments { get; } = new Repository<LeavePolicyAssignment>(context);
    public IRepository<LeaveBalance> Balances { get; } = new Repository<LeaveBalance>(context);

    /// <summary>Returns a tracked balance so allocations and approvals persist.</summary>
    public Task<LeaveBalance?> GetBalanceAsync(
        Guid employeeId, Guid leaveTypeId, int year, CancellationToken cancellationToken = default) =>
        Context.LeaveBalances.FirstOrDefaultAsync(
            b => b.EmployeeId == employeeId && b.LeaveTypeId == leaveTypeId && b.Year == year,
            cancellationToken);
}
