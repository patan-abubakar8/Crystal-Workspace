using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Infrastructure.Repositories;

/// <summary>Organization module: departments, designations, employees, units and history.</summary>
public sealed class OrganizationRepository(ApplicationDbContext context)
    : Repository<Employee>(context), IOrganizationRepository
{
    public IRepository<Department> Departments { get; } = new Repository<Department>(context);
    public IRepository<DepartmentHistory> DepartmentHistory { get; } = new Repository<DepartmentHistory>(context);
    public IRepository<DepartmentTransfer> DepartmentTransfers { get; } = new Repository<DepartmentTransfer>(context);
    public IRepository<Designation> Designations { get; } = new Repository<Designation>(context);
    public IRepository<EmployeeDocument> Documents { get; } = new Repository<EmployeeDocument>(context);
    public IRepository<EmergencyContact> EmergencyContacts { get; } = new Repository<EmergencyContact>(context);
    public IRepository<OrganizationalUnit> OrganizationalUnits { get; } = new Repository<OrganizationalUnit>(context);
    public IRepository<EmployeeAssignment> Assignments { get; } = new Repository<EmployeeAssignment>(context);
    public IRepository<ReportingRelationship> ReportingRelationships { get; } = new Repository<ReportingRelationship>(context);
    public IRepository<EmployeeHistory> History { get; } = new Repository<EmployeeHistory>(context);
    public IRepository<EmployeeDraft> Drafts { get; } = new Repository<EmployeeDraft>(context);
    public IRepository<EmployeeChecklist> Checklists { get; } = new Repository<EmployeeChecklist>(context);
    public IRepository<EmployeeChecklistTask> ChecklistTasks { get; } = new Repository<EmployeeChecklistTask>(context);

    public Task<Employee?> GetByEmailAsync(Guid tenantId, string email, CancellationToken cancellationToken = default)
    {
        var normalized = email.Trim().ToLowerInvariant();

        return Context.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.TenantId == tenantId && e.Email.ToLower() == normalized, cancellationToken);
    }

    public Task<Employee?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        Context.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.UserId == userId, cancellationToken);

    public Task<Employee?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default) =>
        Context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .Include(e => e.Designation)
            .Include(e => e.Manager)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public Task<List<Employee>> GetByDepartmentAsync(Guid tenantId, Guid departmentId, CancellationToken cancellationToken = default) =>
        Context.Employees
            .AsNoTracking()
            .Where(e => e.TenantId == tenantId && e.DepartmentId == departmentId)
            .OrderBy(e => e.FirstName)
            .ToListAsync(cancellationToken);

    public Task<bool> EmployeeCodeExistsAsync(Guid tenantId, string code, CancellationToken cancellationToken = default)
    {
        var normalized = code.Trim().ToLowerInvariant();

        return Context.Employees.AnyAsync(
            e => e.TenantId == tenantId && e.EmployeeCode.ToLower() == normalized, cancellationToken);
    }

    public IQueryable<Employee> QueryWithDepartment() =>
        Context.Employees
            .AsNoTracking()
            .Include(e => e.Department);
}
