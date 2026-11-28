using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Infrastructure.Repositories;

/// <summary>Attendance module: daily records, policies and regularization requests.</summary>
public sealed class AttendanceRepository(ApplicationDbContext context)
    : Repository<AttendanceRecord>(context), IAttendanceRepository
{
    public IRepository<AttendancePolicy> Policies { get; } = new Repository<AttendancePolicy>(context);
    public IRepository<RegularizationRequest> Regularizations { get; } = new Repository<RegularizationRequest>(context);

    /// <summary>Returns a tracked record so punch in/out and corrections persist.</summary>
    public Task<AttendanceRecord?> GetForDayAsync(Guid employeeId, DateOnly date, CancellationToken cancellationToken = default) =>
        Context.AttendanceRecords
            .FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.Date == date, cancellationToken);

    public Task<List<AttendanceRecord>> GetRangeAsync(Guid employeeId, DateOnly from, DateOnly to, CancellationToken cancellationToken = default) =>
        Context.AttendanceRecords
            .AsNoTracking()
            .Where(a => a.EmployeeId == employeeId && a.Date >= from && a.Date <= to)
            .OrderBy(a => a.Date)
            .ToListAsync(cancellationToken);
}
