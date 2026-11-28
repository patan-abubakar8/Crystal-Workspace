using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Infrastructure.Repositories;

/// <summary>Payroll module: salary structures, runs and payslips.</summary>
public sealed class PayrollRepository(ApplicationDbContext context)
    : Repository<SalaryStructure>(context), IPayrollRepository
{
    public IRepository<PayrollRun> Runs { get; } = new Repository<PayrollRun>(context);
    public IRepository<Payslip> Payslips { get; } = new Repository<Payslip>(context);

    public Task<SalaryStructure?> GetActiveStructureAsync(Guid employeeId, CancellationToken cancellationToken = default) =>
        Context.SalaryStructures
            .AsNoTracking()
            .Where(s => s.EmployeeId == employeeId && s.IsActive)
            .OrderByDescending(s => s.EffectiveFrom)
            .FirstOrDefaultAsync(cancellationToken);
}
