using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces;
using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Application.Interfaces.Services;
using CrystalSpace.Application.Mappings;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Application.Services;

public sealed class PayrollService(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock) : IPayrollService
{
    // ------------------------------------------------------------ salary structures

    public async Task<SalaryStructureDto?> GetStructureAsync(Guid employeeId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeAsync(tenantId, employeeId, ct);

        var structure = await unitOfWork.Payroll.GetActiveStructureAsync(employeeId, ct);
        if (structure is null)
            return null;

        var employee = await unitOfWork.Organization.Query()
            .FirstAsync(e => e.Id == employeeId, ct);

        structure.Employee = employee;
        return structure.ToDto();
    }

    public async Task<IReadOnlyList<SalaryStructureDto>> GetStructureHistoryAsync(Guid employeeId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeAsync(tenantId, employeeId, ct);

        var structures = await unitOfWork.Payroll.Query()
            .Where(s => s.TenantId == tenantId && s.EmployeeId == employeeId)
            .Include(s => s.Employee)
            .OrderByDescending(s => s.EffectiveFrom)
            .ToListAsync(ct);

        return structures.Select(s => s.ToDto()).ToList();
    }

    /// <summary>Compatibility entry point: saving a structure from Payroll creates a revision.</summary>
    public Task<SalaryStructureDto> UpsertStructureAsync(
        Guid employeeId, UpsertSalaryStructureRequest request, CancellationToken ct = default) =>
        CreateRevisionAsync(employeeId, request, ct);

    public async Task<SalaryStructureDto> CreateRevisionAsync(
        Guid employeeId, UpsertSalaryStructureRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeAsync(tenantId, employeeId, ct);
        await EnsureEffectiveDateIsFreeAsync(tenantId, employeeId, request.EffectiveFrom, null, ct);

        var structure = BuildRevision(tenantId, employeeId, request);

        await unitOfWork.Payroll.AddAsync(structure, ct);
        await unitOfWork.SaveChangesAsync(ct);

        await NormalizeTimelineAsync(tenantId, employeeId, ct);
        await AddCompensationHistoryAsync(tenantId, employeeId, "SalaryRevisionCreated", structure.Id,
            $"Salary revision effective {request.EffectiveFrom:yyyy-MM-dd}", ct);
        await unitOfWork.SaveChangesAsync(ct);

        structure.Employee = await unitOfWork.Organization.Query().FirstAsync(e => e.Id == employeeId, ct);
        return structure.ToDto();
    }

    public async Task<SalaryStructureDto> UpdateRevisionAsync(
        Guid employeeId, Guid revisionId, UpsertSalaryStructureRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeAsync(tenantId, employeeId, ct);

        var revision = await unitOfWork.Payroll.Query(false)
            .FirstOrDefaultAsync(s => s.Id == revisionId && s.TenantId == tenantId && s.EmployeeId == employeeId, ct)
            ?? throw new NotFoundException("Salary revision not found");

        await EnsureEffectiveDateIsFreeAsync(tenantId, employeeId, request.EffectiveFrom, revision.Id, ct);

        Apply(revision, request);
        revision.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);

        await NormalizeTimelineAsync(tenantId, employeeId, ct);
        await AddCompensationHistoryAsync(tenantId, employeeId, "SalaryRevisionUpdated", revision.Id,
            $"Salary revision effective {request.EffectiveFrom:yyyy-MM-dd} updated", ct);
        await unitOfWork.SaveChangesAsync(ct);

        revision.Employee = await unitOfWork.Organization.Query().FirstAsync(e => e.Id == employeeId, ct);
        return revision.ToDto();
    }

    public async Task<OperationResult> DeleteRevisionAsync(
        Guid employeeId, Guid revisionId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeAsync(tenantId, employeeId, ct);

        var revision = await unitOfWork.Payroll.Query(false)
            .FirstOrDefaultAsync(s => s.Id == revisionId && s.TenantId == tenantId && s.EmployeeId == employeeId, ct)
            ?? throw new NotFoundException("Salary revision not found");

        var periodEnd = revision.EffectiveTo ?? clock.Today;
        var settledRuns = await unitOfWork.Payroll.Payslips.Query()
            .Where(payslip => payslip.TenantId == tenantId &&
                              payslip.EmployeeId == employeeId &&
                              payslip.PayrollRun != null &&
                              (payslip.PayrollRun.Status == PayrollRunStatus.Approved ||
                               payslip.PayrollRun.Status == PayrollRunStatus.Paid))
            .Select(payslip => new { payslip.PayrollRun!.Year, payslip.PayrollRun.Month })
            .ToListAsync(ct);

        var usedByPayroll = settledRuns.Any(run =>
        {
            var monthStart = new DateOnly(run.Year, run.Month, 1);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);
            return monthStart <= periodEnd && monthEnd >= revision.EffectiveFrom;
        });

        if (usedByPayroll)
            throw new BusinessRuleException(
                "This revision is part of an approved or paid payroll run and cannot be deleted");

        unitOfWork.Payroll.Remove(revision);
        await unitOfWork.SaveChangesAsync(ct);

        await NormalizeTimelineAsync(tenantId, employeeId, ct);
        await AddCompensationHistoryAsync(tenantId, employeeId, "SalaryRevisionDeleted", revision.Id,
            $"Salary revision effective {revision.EffectiveFrom:yyyy-MM-dd} deleted", ct);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Salary revision deleted");
    }

    private SalaryStructure BuildRevision(
        Guid tenantId, Guid employeeId, UpsertSalaryStructureRequest request)
    {
        var structure = new SalaryStructure { TenantId = tenantId, EmployeeId = employeeId };
        Apply(structure, request);
        structure.CreatedByUserId = currentUser.UserId;
        return structure;
    }

    private static void Apply(SalaryStructure structure, UpsertSalaryStructureRequest request)
    {
        structure.Basic = request.Basic;
        structure.Hra = request.Hra;
        structure.Conveyance = request.Conveyance;
        structure.MedicalAllowance = request.MedicalAllowance;
        structure.SpecialAllowance = request.SpecialAllowance;
        structure.ProvidentFund = request.ProvidentFund;
        structure.ProfessionalTax = request.ProfessionalTax;
        structure.Tds = request.Tds;
        structure.Gross = request.Basic + request.Hra + request.Conveyance +
                         request.MedicalAllowance + request.SpecialAllowance;
        structure.Net = structure.Gross -
                        (request.ProvidentFund + request.ProfessionalTax + request.Tds);
        structure.Currency = string.IsNullOrWhiteSpace(request.Currency)
            ? "USD"
            : request.Currency.Trim().ToUpperInvariant();
        structure.EffectiveFrom = request.EffectiveFrom;
        structure.RevisionReason = request.RevisionReason;
    }

    /// <summary>
    /// Re-derives the effective window of every revision from the ordered timeline:
    /// each one ends the day before the next begins, and only the open-ended
    /// revision stays active. This keeps payroll calculation unambiguous after any
    /// create, edit or delete.
    /// </summary>
    private async Task NormalizeTimelineAsync(Guid tenantId, Guid employeeId, CancellationToken ct)
    {
        var revisions = await unitOfWork.Payroll.Query(false)
            .Where(s => s.TenantId == tenantId && s.EmployeeId == employeeId)
            .OrderBy(s => s.EffectiveFrom)
            .ThenBy(s => s.CreatedAt)
            .ToListAsync(ct);

        for (var index = 0; index < revisions.Count; index++)
        {
            var revision = revisions[index];
            var next = index + 1 < revisions.Count ? revisions[index + 1] : null;

            revision.EffectiveTo = next is null ? null : next.EffectiveFrom.AddDays(-1);
            revision.IsActive = next is null;
            revision.UpdatedAt = clock.UtcNow;
        }
    }

    private async Task EnsureEffectiveDateIsFreeAsync(
        Guid tenantId, Guid employeeId, DateOnly effectiveFrom, Guid? excludeRevisionId, CancellationToken ct)
    {
        var taken = await unitOfWork.Payroll.Query()
            .AnyAsync(s => s.TenantId == tenantId &&
                           s.EmployeeId == employeeId &&
                           s.EffectiveFrom == effectiveFrom &&
                           (excludeRevisionId == null || s.Id != excludeRevisionId), ct);

        if (taken)
            throw new ConflictException($"A salary revision already starts on {effectiveFrom:yyyy-MM-dd}");
    }

    /// <summary>Records the change without copying salary amounts into the audit trail.</summary>
    private async Task AddCompensationHistoryAsync(
        Guid tenantId, Guid employeeId, string action, Guid revisionId, string details, CancellationToken ct) =>
        await unitOfWork.Organization.History.AddAsync(new EmployeeHistory
        {
            TenantId = tenantId,
            EmployeeId = employeeId,
            Action = action,
            Entity = "Compensation",
            EntityId = revisionId,
            Details = details,
            PerformedBy = currentUser.Email ?? "system",
            PerformedByUserId = currentUser.UserId,
            OccurredAt = clock.UtcNow
        }, ct);

    // ------------------------------------------------------------ payroll runs

    public async Task<PagedResult<PayrollRunDto>> GetRunsAsync(PageQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var runs = unitOfWork.Payroll.Runs.Query()
            .Where(r => r.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            runs = runs.Where(r => (r.Notes ?? string.Empty).ToLower().Contains(term));
        }

        var paged = await runs
            .OrderByDescending(r => r.Year)
            .ThenByDescending(r => r.Month)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return paged.Map(r => r.ToDto());
    }

    public async Task<PayrollRunDetailsDto> GetRunAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var run = await FindRunAsync(tenantId, id, ct);

        var payslips = await unitOfWork.Payroll.Payslips.Query()
            .Where(p => p.TenantId == tenantId && p.PayrollRunId == id)
            .Include(p => p.PayrollRun)
            .Include(p => p.Employee)
            .OrderBy(p => p.Employee!.FirstName)
            .ToListAsync(ct);

        return new PayrollRunDetailsDto(run.ToDto(), payslips.Select(p => p.ToDto()).ToList());
    }

    public async Task<PayrollRunDto> CreateRunAsync(CreatePayrollRunRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        if (request.Month is < 1 or > 12)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["month"] = ["Month must be between 1 and 12"]
            });

        if (request.Year is < 2000 or > 2100)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["year"] = ["Year must be between 2000 and 2100"]
            });

        var duplicate = await unitOfWork.Payroll.Runs.ExistsAsync(
            r => r.TenantId == tenantId &&
                 r.Month == request.Month &&
                 r.Year == request.Year &&
                 r.Status != PayrollRunStatus.Cancelled, ct);

        if (duplicate)
            throw new ConflictException($"A payroll run for {request.Month:00}/{request.Year} already exists");

        var run = new PayrollRun
        {
            TenantId = tenantId,
            Month = request.Month,
            Year = request.Year,
            Status = PayrollRunStatus.Draft,
            Notes = request.Notes
        };

        await unitOfWork.Payroll.Runs.AddAsync(run, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return run.ToDto();
    }

    public async Task<PayrollRunDto> CalculateRunAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var run = await FindRunAsync(tenantId, id, ct);

        if (run.Status is PayrollRunStatus.Approved or PayrollRunStatus.Paid)
            throw new BusinessRuleException("Approved or paid payroll runs cannot be recalculated");

        var monthStart = new DateOnly(run.Year, run.Month, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);

        var existingPayslips = await unitOfWork.Payroll.Payslips.Query(false)
            .Where(p => p.TenantId == tenantId && p.PayrollRunId == id)
            .ToListAsync(ct);

        if (existingPayslips.Count > 0)
            unitOfWork.Payroll.Payslips.RemoveRange(existingPayslips);

        var structures = await unitOfWork.Payroll.Query()
            .Where(s => s.TenantId == tenantId && s.IsActive &&
                        s.EffectiveFrom <= monthEnd &&
                        (s.EffectiveTo == null || s.EffectiveTo >= monthStart))
            .Include(s => s.Employee)
            .ToListAsync(ct);

        if (structures.Count == 0)
            throw new BusinessRuleException("No active salary structures fall within this payroll period");

        var attendance = await unitOfWork.Attendance.Query()
            .Where(a => a.TenantId == tenantId && a.Date >= monthStart && a.Date <= monthEnd)
            .GroupBy(a => a.EmployeeId)
            .Select(g => new
            {
                EmployeeId = g.Key,
                Days = g.Count(a => a.ClockIn != null)
            })
            .ToDictionaryAsync(x => x.EmployeeId, x => x.Days, ct);

        var totalGross = 0m;
        var totalDeductions = 0m;
        var totalNet = 0m;
        var count = 0;

        foreach (var structure in structures.GroupBy(s => s.EmployeeId).Select(g => g.OrderByDescending(s => s.EffectiveFrom).First()))
        {
            var allowances = structure.Conveyance + structure.MedicalAllowance + structure.SpecialAllowance;
            var gross = structure.Basic + structure.Hra + allowances;
            var otherDeductions = 0m;
            var net = gross - (structure.ProvidentFund + structure.ProfessionalTax + structure.Tds + otherDeductions);

            var payslip = new Payslip
            {
                TenantId = tenantId,
                PayrollRunId = id,
                EmployeeId = structure.EmployeeId,
                Basic = structure.Basic,
                Hra = structure.Hra,
                Allowances = allowances,
                Gross = gross,
                ProvidentFund = structure.ProvidentFund,
                ProfessionalTax = structure.ProfessionalTax,
                Tds = structure.Tds,
                OtherDeductions = otherDeductions,
                Net = net,
                DaysWorked = attendance.GetValueOrDefault(structure.EmployeeId),
                Currency = structure.Currency
            };

            await unitOfWork.Payroll.Payslips.AddAsync(payslip, ct);

            totalGross += gross;
            totalDeductions += structure.ProvidentFund + structure.ProfessionalTax + structure.Tds + otherDeductions;
            totalNet += net;
            count++;
        }

        run.TotalGross = totalGross;
        run.TotalDeductions = totalDeductions;
        run.TotalNet = totalNet;
        run.EmployeeCount = count;
        run.Status = PayrollRunStatus.Processing;
        run.ProcessedAt = clock.UtcNow;
        run.ProcessedByUserId = currentUser.UserId;
        run.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return run.ToDto();
    }

    public async Task<PayrollRunDto> ApproveRunAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var run = await FindRunAsync(tenantId, id, ct);

        if (run.Status == PayrollRunStatus.Paid)
            throw new BusinessRuleException("This payroll run has already been paid");

        if (run.EmployeeCount == 0)
            throw new BusinessRuleException("Calculate the payroll run before approving it");

        run.Status = PayrollRunStatus.Approved;
        run.ProcessedAt ??= clock.UtcNow;
        run.ProcessedByUserId ??= currentUser.UserId;
        run.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return run.ToDto();
    }

    public async Task<PayrollRunDto> MarkRunPaidAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var run = await FindRunAsync(tenantId, id, ct);

        if (run.Status != PayrollRunStatus.Approved)
            throw new BusinessRuleException("Only approved payroll runs can be marked as paid");

        run.Status = PayrollRunStatus.Paid;
        run.UpdatedAt = clock.UtcNow;

        var payslips = await unitOfWork.Payroll.Payslips.Query(false)
            .Where(p => p.TenantId == tenantId && p.PayrollRunId == id)
            .ToListAsync(ct);

        foreach (var payslip in payslips)
        {
            payslip.PaidAt = clock.UtcNow;
            payslip.UpdatedAt = clock.UtcNow;
        }

        await unitOfWork.SaveChangesAsync(ct);
        return run.ToDto();
    }

    public async Task<OperationResult> DeleteRunAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var run = await FindRunAsync(tenantId, id, ct, tracked: true);

        if (run.Status is PayrollRunStatus.Approved or PayrollRunStatus.Paid)
            throw new BusinessRuleException("Approved or paid payroll runs cannot be deleted");

        var payslips = await unitOfWork.Payroll.Payslips.Query(false)
            .Where(p => p.TenantId == tenantId && p.PayrollRunId == id)
            .ToListAsync(ct);

        if (payslips.Count > 0)
            unitOfWork.Payroll.Payslips.RemoveRange(payslips);

        unitOfWork.Payroll.Runs.Remove(run);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Payroll run deleted");
    }

    // ------------------------------------------------------------ payslips

    public async Task<IReadOnlyList<PayslipDto>> GetPayslipsAsync(Guid? employeeId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var payslips = unitOfWork.Payroll.Payslips.Query()
            .Where(p => p.TenantId == tenantId)
            .Include(p => p.PayrollRun)
            .Include(p => p.Employee)
            .AsQueryable();

        if (employeeId is { } employeeFilter)
            payslips = payslips.Where(p => p.EmployeeId == employeeFilter);

        var items = await payslips
            .OrderByDescending(p => p.PayrollRun!.Year)
            .ThenByDescending(p => p.PayrollRun!.Month)
            .ThenBy(p => p.Employee!.FirstName)
            .ToListAsync(ct);

        return items.Select(p => p.ToDto()).ToList();
    }

    public async Task<PayslipDto> GetPayslipAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var payslip = await unitOfWork.Payroll.Payslips.Query()
            .Where(p => p.TenantId == tenantId && p.Id == id)
            .Include(p => p.PayrollRun)
            .Include(p => p.Employee)
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Payslip not found");

        return payslip.ToDto();
    }

    // ------------------------------------------------------------ helpers

    private async Task<PayrollRun> FindRunAsync(Guid tenantId, Guid id, CancellationToken ct, bool tracked = false)
    {
        var query = tracked ? unitOfWork.Payroll.Runs.Query(false) : unitOfWork.Payroll.Runs.Query();

        return await query.FirstOrDefaultAsync(r => r.Id == id && r.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Payroll run not found");
    }

    private async Task EnsureEmployeeAsync(Guid tenantId, Guid employeeId, CancellationToken ct)
    {
        if (!await unitOfWork.Organization.ExistsAsync(e => e.Id == employeeId && e.TenantId == tenantId, ct))
            throw new NotFoundException("Employee not found");
    }
}
