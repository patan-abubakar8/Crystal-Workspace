using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces;
using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Application.Interfaces.Services;
using CrystalSpace.Application.Mappings;
using CrystalSpace.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Application.Services;

public sealed class OrganizationService(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock) : IOrganizationService
{
    // ------------------------------------------------------------ departments

    public async Task<IReadOnlyList<DepartmentDto>> GetDepartmentsAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var departments = await unitOfWork.Organization.Departments.Query()
            .Where(d => d.TenantId == tenantId)
            .OrderBy(d => d.Name)
            .ToListAsync(ct);

        var counts = await EmployeeCountsByDepartmentAsync(tenantId, ct);
        var managers = await EmployeeNamesAsync(
            departments.Where(d => d.ManagerEmployeeId.HasValue)
                .Select(d => d.ManagerEmployeeId!.Value), ct);

        return departments
            .Select(d => d.ToDto(
                counts.GetValueOrDefault(d.Id),
                d.ManagerEmployeeId is { } managerId ? managers.GetValueOrDefault(managerId) : null))
            .ToList();
    }

    public async Task<DepartmentDto> GetDepartmentAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var department = await unitOfWork.Organization.Departments.Query()
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Department not found");

        var counts = await EmployeeCountsByDepartmentAsync(tenantId, ct);
        Dictionary<Guid, string> managers = department.ManagerEmployeeId is { } managerId
            ? await EmployeeNamesAsync([managerId], ct)
            : [];

        return department.ToDto(
            counts.GetValueOrDefault(department.Id),
            department.ManagerEmployeeId is { } mid ? managers.GetValueOrDefault(mid) : null);
    }

    public async Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var code = request.Code.Trim();

        if (await unitOfWork.Organization.Departments.ExistsAsync(
                d => d.TenantId == tenantId && d.Code.ToLower() == code.ToLower(), ct))
            throw new ConflictException($"A department with code '{code}' already exists");

        await EnsureDepartmentParentAsync(tenantId, request.ParentDepartmentId, null, ct);
        await EnsureEmployeeAsync(tenantId, request.ManagerEmployeeId, ct);

        var department = new Department
        {
            TenantId = tenantId,
            Name = request.Name.Trim(),
            Code = code,
            Description = request.Description,
            ParentDepartmentId = request.ParentDepartmentId,
            ManagerEmployeeId = request.ManagerEmployeeId,
            IsActive = true
        };

        await unitOfWork.Organization.Departments.AddAsync(department, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return await GetDepartmentAsync(department.Id, ct);
    }

    public async Task<DepartmentDto> UpdateDepartmentAsync(Guid id, UpdateDepartmentRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var department = await unitOfWork.Organization.Departments.Query(false)
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Department not found");

        var code = request.Code.Trim();
        if (await unitOfWork.Organization.Departments.ExistsAsync(
                d => d.TenantId == tenantId && d.Code.ToLower() == code.ToLower() && d.Id != id, ct))
            throw new ConflictException($"A department with code '{code}' already exists");

        await EnsureDepartmentParentAsync(tenantId, request.ParentDepartmentId, id, ct);
        await EnsureEmployeeAsync(tenantId, request.ManagerEmployeeId, ct);

        department.Name = request.Name.Trim();
        department.Code = code;
        department.Description = request.Description;
        department.ParentDepartmentId = request.ParentDepartmentId;
        department.ManagerEmployeeId = request.ManagerEmployeeId;
        department.IsActive = request.IsActive;
        department.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await GetDepartmentAsync(id, ct);
    }

    public async Task<OperationResult> DeleteDepartmentAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var department = await unitOfWork.Organization.Departments.Query(false)
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Department not found");

        if (await unitOfWork.Organization.ExistsAsync(e => e.TenantId == tenantId && e.DepartmentId == id, ct))
            throw new BusinessRuleException("Move employees out of this department before deleting it");

        if (await unitOfWork.Organization.Departments.ExistsAsync(
                d => d.TenantId == tenantId && d.ParentDepartmentId == id, ct))
            throw new BusinessRuleException("Delete or reparent child departments first");

        unitOfWork.Organization.Departments.Remove(department);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Department deleted");
    }

    // ------------------------------------------------------------ designations

    public async Task<IReadOnlyList<DesignationDto>> GetDesignationsAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var designations = await unitOfWork.Organization.Designations.Query()
            .Where(d => d.TenantId == tenantId)
            .OrderBy(d => d.Level)
            .ThenBy(d => d.Title)
            .ToListAsync(ct);

        var counts = await unitOfWork.Organization.Query()
            .Where(e => e.TenantId == tenantId)
            .GroupBy(e => e.DesignationId)
            .Select(g => new { DesignationId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.DesignationId, x => x.Count, ct);

        return designations.Select(d => d.ToDto(counts.GetValueOrDefault(d.Id))).ToList();
    }

    public async Task<DesignationDto> GetDesignationAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var designation = await unitOfWork.Organization.Designations.Query()
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Designation not found");

        var count = await unitOfWork.Organization.CountAsync(
            e => e.TenantId == tenantId && e.DesignationId == id, ct);

        return designation.ToDto(count);
    }

    public async Task<DesignationDto> CreateDesignationAsync(CreateDesignationRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var title = request.Title.Trim();

        if (await unitOfWork.Organization.Designations.ExistsAsync(
                d => d.TenantId == tenantId && d.Title.ToLower() == title.ToLower(), ct))
            throw new ConflictException($"A designation titled '{title}' already exists");

        var designation = new Designation
        {
            TenantId = tenantId,
            Title = title,
            Level = request.Level,
            Description = request.Description,
            IsActive = true
        };

        await unitOfWork.Organization.Designations.AddAsync(designation, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return designation.ToDto(0);
    }

    public async Task<DesignationDto> UpdateDesignationAsync(Guid id, UpdateDesignationRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var designation = await unitOfWork.Organization.Designations.Query(false)
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Designation not found");

        var title = request.Title.Trim();
        if (await unitOfWork.Organization.Designations.ExistsAsync(
                d => d.TenantId == tenantId && d.Title.ToLower() == title.ToLower() && d.Id != id, ct))
            throw new ConflictException($"A designation titled '{title}' already exists");

        designation.Title = title;
        designation.Level = request.Level;
        designation.Description = request.Description;
        designation.IsActive = request.IsActive;
        designation.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await GetDesignationAsync(id, ct);
    }

    public async Task<OperationResult> DeleteDesignationAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var designation = await unitOfWork.Organization.Designations.Query(false)
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Designation not found");

        if (await unitOfWork.Organization.ExistsAsync(e => e.TenantId == tenantId && e.DesignationId == id, ct))
            throw new BusinessRuleException("Employees still hold this designation");

        unitOfWork.Organization.Designations.Remove(designation);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Designation deleted");
    }

    // ------------------------------------------------------------ organizational units

    public async Task<IReadOnlyList<OrganizationalUnitDto>> GetUnitsAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var units = await unitOfWork.Organization.OrganizationalUnits.Query()
            .Where(u => u.TenantId == tenantId)
            .OrderBy(u => u.Name)
            .ToListAsync(ct);

        var counts = await MemberCountsByUnitAsync(tenantId, ct);

        return units.Select(u => u.ToDto(counts.GetValueOrDefault(u.Id))).ToList();
    }

    public async Task<IReadOnlyList<OrganizationalUnitNodeDto>> GetUnitTreeAsync(CancellationToken ct = default)
    {
        var units = await GetUnitsAsync(ct);
        var lookup = units.ToLookup(u => u.ParentId);

        List<OrganizationalUnitNodeDto> Build(Guid? parentId) =>
            lookup[parentId]
                .OrderBy(u => u.Name)
                .Select(u => new OrganizationalUnitNodeDto(u.Id, u.Name, u.Code, u.Type, u.HeadEmployeeId, Build(u.Id)))
                .ToList();

        return Build(null);
    }

    public async Task<IReadOnlyList<OrganizationalUnitDto>> SearchUnitsAsync(string query, CancellationToken ct = default)
    {
        var units = await GetUnitsAsync(ct);

        if (string.IsNullOrWhiteSpace(query))
            return units;

        var term = query.Trim().ToLowerInvariant();
        return units
            .Where(u => u.Name.ToLower().Contains(term) || u.Code.ToLower().Contains(term) || u.Type.ToLower().Contains(term))
            .ToList();
    }

    public async Task<OrganizationalUnitDto> GetUnitAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var unit = await unitOfWork.Organization.OrganizationalUnits.Query()
            .FirstOrDefaultAsync(u => u.Id == id && u.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Organizational unit not found");

        var count = await unitOfWork.Organization.Assignments.CountAsync(
            a => a.TenantId == tenantId && a.OrganizationalUnitId == id && a.EndDate == null, ct);

        return unit.ToDto(count);
    }

    public async Task<IReadOnlyList<OrganizationalUnitDto>> GetUnitChildrenAsync(Guid id, CancellationToken ct = default)
    {
        await GetUnitAsync(id, ct);

        var units = await GetUnitsAsync(ct);
        return units.Where(u => u.ParentId == id).OrderBy(u => u.Name).ToList();
    }

    public async Task<OrganizationalUnitDto> CreateUnitAsync(CreateOrganizationalUnitRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var code = request.Code.Trim();

        if (await unitOfWork.Organization.OrganizationalUnits.ExistsAsync(
                u => u.TenantId == tenantId && u.Code.ToLower() == code.ToLower(), ct))
            throw new ConflictException($"An organizational unit with code '{code}' already exists");

        await EnsureUnitParentAsync(tenantId, request.ParentId, null, ct);
        await EnsureEmployeeAsync(tenantId, request.HeadEmployeeId, ct);

        var unit = new OrganizationalUnit
        {
            TenantId = tenantId,
            Name = request.Name.Trim(),
            Code = code,
            Type = string.IsNullOrWhiteSpace(request.Type) ? "Team" : request.Type.Trim(),
            ParentId = request.ParentId,
            HeadEmployeeId = request.HeadEmployeeId,
            Description = request.Description
        };

        await unitOfWork.Organization.OrganizationalUnits.AddAsync(unit, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return unit.ToDto(0);
    }

    public async Task<OrganizationalUnitDto> UpdateUnitAsync(Guid id, UpdateOrganizationalUnitRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var unit = await unitOfWork.Organization.OrganizationalUnits.Query(false)
            .FirstOrDefaultAsync(u => u.Id == id && u.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Organizational unit not found");

        var code = request.Code.Trim();
        if (await unitOfWork.Organization.OrganizationalUnits.ExistsAsync(
                u => u.TenantId == tenantId && u.Code.ToLower() == code.ToLower() && u.Id != id, ct))
            throw new ConflictException($"An organizational unit with code '{code}' already exists");

        await EnsureUnitParentAsync(tenantId, request.ParentId, id, ct);
        await EnsureEmployeeAsync(tenantId, request.HeadEmployeeId, ct);

        unit.Name = request.Name.Trim();
        unit.Code = code;
        unit.Type = string.IsNullOrWhiteSpace(request.Type) ? unit.Type : request.Type.Trim();
        unit.ParentId = request.ParentId;
        unit.HeadEmployeeId = request.HeadEmployeeId;
        unit.Description = request.Description;
        unit.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await GetUnitAsync(id, ct);
    }

    public async Task<OperationResult> ArchiveUnitAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var unit = await unitOfWork.Organization.OrganizationalUnits.Query(false)
            .FirstOrDefaultAsync(u => u.Id == id && u.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Organizational unit not found");

        unit.IsArchived = true;
        unit.UpdatedAt = clock.UtcNow;

        var assignments = await unitOfWork.Organization.Assignments.Query(false)
            .Where(a => a.TenantId == tenantId && a.OrganizationalUnitId == id && a.EndDate == null)
            .ToListAsync(ct);

        foreach (var assignment in assignments)
        {
            assignment.EndDate = clock.UtcNow;
            assignment.UpdatedAt = clock.UtcNow;
        }

        await unitOfWork.SaveChangesAsync(ct);
        return OperationResult.Done("Organizational unit archived");
    }

    // ------------------------------------------------------------ assignments

    public async Task<IReadOnlyList<EmployeeAssignmentDto>> GetAssignmentsAsync(Guid? unitId = null, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var query = unitOfWork.Organization.Assignments.Query()
            .Where(a => a.TenantId == tenantId);

        if (unitId is { } filterUnitId)
            query = query.Where(a => a.OrganizationalUnitId == filterUnitId);

        var assignments = await query.OrderByDescending(a => a.StartDate).ToListAsync(ct);
        if (assignments.Count == 0)
            return [];

        var employees = await EmployeeNamesAsync(assignments.Select(a => a.EmployeeId), ct);
        var units = await unitOfWork.Organization.OrganizationalUnits.Query()
            .Where(u => u.TenantId == tenantId)
            .Select(u => new { u.Id, u.Name })
            .ToDictionaryAsync(u => u.Id, u => u.Name, ct);

        return assignments
            .Select(a => a.ToDto(
                employees.GetValueOrDefault(a.EmployeeId) ?? string.Empty,
                units.GetValueOrDefault(a.OrganizationalUnitId) ?? string.Empty))
            .ToList();
    }

    public async Task<EmployeeAssignmentDto> CreateAssignmentAsync(CreateEmployeeAssignmentRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        await EnsureEmployeeAsync(tenantId, request.EmployeeId, ct, required: true);
        var unit = await unitOfWork.Organization.OrganizationalUnits.Query()
            .FirstOrDefaultAsync(u => u.Id == request.OrganizationalUnitId && u.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Organizational unit not found");

        if (request.IsPrimary)
        {
            var current = await unitOfWork.Organization.Assignments.Query(false)
                .Where(a => a.TenantId == tenantId && a.EmployeeId == request.EmployeeId && a.IsPrimary && a.EndDate == null)
                .ToListAsync(ct);

            foreach (var item in current)
                item.IsPrimary = false;
        }

        var assignment = new EmployeeAssignment
        {
            TenantId = tenantId,
            EmployeeId = request.EmployeeId,
            OrganizationalUnitId = request.OrganizationalUnitId,
            Role = string.IsNullOrWhiteSpace(request.Role) ? "Member" : request.Role.Trim(),
            IsPrimary = request.IsPrimary,
            StartDate = request.StartDate ?? clock.UtcNow
        };

        await unitOfWork.Organization.Assignments.AddAsync(assignment, ct);
        await AddHistoryAsync(tenantId, request.EmployeeId, "Assigned", $"Assigned to unit {unit.Name}", ct);
        await unitOfWork.SaveChangesAsync(ct);

        var employee = await EmployeeNamesAsync([request.EmployeeId], ct);
        return assignment.ToDto(
            employee.GetValueOrDefault(request.EmployeeId) ?? string.Empty,
            unit.Name);
    }

    public async Task<OperationResult> TransferEmployeeAsync(Guid employeeId, Guid unitId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        await EnsureEmployeeAsync(tenantId, employeeId, ct, required: true);
        var unit = await unitOfWork.Organization.OrganizationalUnits.Query()
            .FirstOrDefaultAsync(u => u.Id == unitId && u.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Organizational unit not found");

        var assignments = await unitOfWork.Organization.Assignments.Query(false)
            .Where(a => a.TenantId == tenantId && a.EmployeeId == employeeId && a.EndDate == null)
            .ToListAsync(ct);

        foreach (var assignment in assignments)
        {
            assignment.EndDate = clock.UtcNow;
            assignment.IsPrimary = false;
            assignment.UpdatedAt = clock.UtcNow;
        }

        await unitOfWork.Organization.Assignments.AddAsync(new EmployeeAssignment
        {
            TenantId = tenantId,
            EmployeeId = employeeId,
            OrganizationalUnitId = unitId,
            Role = "Member",
            IsPrimary = true,
            StartDate = clock.UtcNow
        }, ct);

        await AddHistoryAsync(tenantId, employeeId, "Transferred", $"Transferred to unit {unit.Name}", ct);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done($"Employee transferred to {unit.Name}");
    }

    public async Task<OperationResult> RemoveAssignmentAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var assignment = await unitOfWork.Organization.Assignments.Query(false)
            .FirstOrDefaultAsync(a => a.Id == id && a.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Assignment not found");

        unitOfWork.Organization.Assignments.Remove(assignment);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Assignment removed");
    }

    // ------------------------------------------------------------ reporting

    public async Task<IReadOnlyList<ReportingRelationshipDto>> GetReportingAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var relationships = await unitOfWork.Organization.ReportingRelationships.Query()
            .Where(r => r.TenantId == tenantId)
            .ToListAsync(ct);

        if (relationships.Count == 0)
            return [];

        var names = await EmployeeNamesAsync(
            relationships.Select(r => r.EmployeeId).Concat(relationships.Select(r => r.ManagerId)), ct);

        return relationships
            .Select(r => r.ToDto(
                names.GetValueOrDefault(r.EmployeeId) ?? string.Empty,
                names.GetValueOrDefault(r.ManagerId) ?? string.Empty))
            .ToList();
    }

    public async Task<ReportingRelationshipDto> SetReportingAsync(SetReportingRelationshipRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        if (request.EmployeeId == request.ManagerId)
            throw new BusinessRuleException("An employee cannot report to themselves");

        await EnsureEmployeeAsync(tenantId, request.EmployeeId, ct, required: true);
        await EnsureEmployeeAsync(tenantId, request.ManagerId, ct, required: true);

        var existing = await unitOfWork.Organization.ReportingRelationships.Query(false)
            .FirstOrDefaultAsync(r => r.TenantId == tenantId &&
                                      r.EmployeeId == request.EmployeeId &&
                                      r.RelationshipType == request.RelationshipType, ct);

        if (existing is null)
        {
            existing = new ReportingRelationship
            {
                TenantId = tenantId,
                EmployeeId = request.EmployeeId,
                ManagerId = request.ManagerId,
                RelationshipType = string.IsNullOrWhiteSpace(request.RelationshipType) ? "Line" : request.RelationshipType.Trim(),
                IsPrimary = request.IsPrimary
            };
            await unitOfWork.Organization.ReportingRelationships.AddAsync(existing, ct);
        }
        else
        {
            existing.ManagerId = request.ManagerId;
            existing.IsPrimary = request.IsPrimary;
            existing.UpdatedAt = clock.UtcNow;
        }

        if (existing.IsPrimary)
        {
            var employee = await unitOfWork.Organization.Query(false)
                .FirstOrDefaultAsync(e => e.Id == request.EmployeeId && e.TenantId == tenantId, ct);

            if (employee is not null)
            {
                employee.ManagerId = request.ManagerId;
                employee.UpdatedAt = clock.UtcNow;
            }
        }

        await AddHistoryAsync(tenantId, request.EmployeeId, "ReportingChanged",
            $"Reporting manager set (type: {existing.RelationshipType})", ct);
        await unitOfWork.SaveChangesAsync(ct);

        var names = await EmployeeNamesAsync([request.EmployeeId, request.ManagerId], ct);
        return existing.ToDto(
            names.GetValueOrDefault(request.EmployeeId) ?? string.Empty,
            names.GetValueOrDefault(request.ManagerId) ?? string.Empty);
    }

    public async Task<OperationResult> RemoveReportingAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var relationship = await unitOfWork.Organization.ReportingRelationships.Query(false)
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Reporting relationship not found");

        unitOfWork.Organization.ReportingRelationships.Remove(relationship);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Reporting relationship removed");
    }

    // ------------------------------------------------------------ history

    public async Task<IReadOnlyList<EmployeeHistoryDto>> GetEmployeeHistoryAsync(Guid employeeId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        await EnsureEmployeeAsync(tenantId, employeeId, ct, required: true);

        var history = await unitOfWork.Organization.History.Query()
            .Where(h => h.TenantId == tenantId && h.EmployeeId == employeeId)
            .OrderByDescending(h => h.OccurredAt)
            .ToListAsync(ct);

        return history.Select(h => h.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<EmployeeHistoryDto>> GetRecentHistoryAsync(int take = 25, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var limit = take is < 1 or > 200 ? 25 : take;

        var history = await unitOfWork.Organization.History.Query()
            .Where(h => h.TenantId == tenantId)
            .OrderByDescending(h => h.OccurredAt)
            .Take(limit)
            .ToListAsync(ct);

        return history.Select(h => h.ToDto()).ToList();
    }

    // ------------------------------------------------------------ helpers

    private async Task<Dictionary<Guid, int>> EmployeeCountsByDepartmentAsync(Guid tenantId, CancellationToken ct) =>
        await unitOfWork.Organization.Query()
            .Where(e => e.TenantId == tenantId)
            .GroupBy(e => e.DepartmentId)
            .Select(g => new { DepartmentId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.DepartmentId, x => x.Count, ct);

    private async Task<Dictionary<Guid, int>> MemberCountsByUnitAsync(Guid tenantId, CancellationToken ct) =>
        await unitOfWork.Organization.Assignments.Query()
            .Where(a => a.TenantId == tenantId && a.EndDate == null)
            .GroupBy(a => a.OrganizationalUnitId)
            .Select(g => new { UnitId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.UnitId, x => x.Count, ct);

    private async Task<Dictionary<Guid, string>> EmployeeNamesAsync(IEnumerable<Guid> ids, CancellationToken ct)
    {
        var distinct = ids.Distinct().ToList();
        if (distinct.Count == 0)
            return [];

        return await unitOfWork.Organization.Query()
            .Where(e => distinct.Contains(e.Id))
            .Select(e => new { e.Id, e.FirstName, e.LastName })
            .ToDictionaryAsync(e => e.Id, e => (e.FirstName + " " + e.LastName).Trim(), ct);
    }

    private async Task EnsureEmployeeAsync(Guid tenantId, Guid? employeeId, CancellationToken ct, bool required = false)
    {
        if (employeeId is not { } id)
        {
            if (required)
                throw new AppValidationException(new Dictionary<string, string[]>
                {
                    ["employeeId"] = ["An employee id is required"]
                });

            return;
        }

        if (!await unitOfWork.Organization.ExistsAsync(e => e.Id == id && e.TenantId == tenantId, ct))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["employeeId"] = ["Employee was not found in this workspace"]
            });
    }

    private async Task EnsureDepartmentParentAsync(Guid tenantId, Guid? parentId, Guid? selfId, CancellationToken ct)
    {
        if (parentId is not { } id)
            return;

        if (selfId is { } current && current == id)
            throw new BusinessRuleException("A department cannot be its own parent");

        if (!await unitOfWork.Organization.Departments.ExistsAsync(d => d.Id == id && d.TenantId == tenantId, ct))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["parentDepartmentId"] = ["Parent department was not found in this workspace"]
            });
    }

    private async Task EnsureUnitParentAsync(Guid tenantId, Guid? parentId, Guid? selfId, CancellationToken ct)
    {
        if (parentId is not { } id)
            return;

        if (selfId is { } current && current == id)
            throw new BusinessRuleException("An organizational unit cannot be its own parent");

        if (!await unitOfWork.Organization.OrganizationalUnits.ExistsAsync(u => u.Id == id && u.TenantId == tenantId, ct))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["parentId"] = ["Parent organizational unit was not found in this workspace"]
            });
    }

    private async Task AddHistoryAsync(Guid tenantId, Guid employeeId, string action, string details, CancellationToken ct) =>
        await unitOfWork.Organization.History.AddAsync(new EmployeeHistory
        {
            TenantId = tenantId,
            EmployeeId = employeeId,
            Action = action,
            Details = details,
            PerformedBy = currentUser.Email ?? "system",
            OccurredAt = clock.UtcNow
        }, ct);
}
