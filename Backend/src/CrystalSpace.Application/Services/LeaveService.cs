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

public sealed class LeaveService(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock) : ILeaveService
{
    // ------------------------------------------------------------ leave types

    public async Task<IReadOnlyList<LeaveTypeDto>> GetTypesAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var types = await unitOfWork.Leaves.Types.Query()
            .Where(t => t.TenantId == tenantId)
            .OrderBy(t => t.Name)
            .ToListAsync(ct);

        return types.Select(t => t.ToDto()).ToList();
    }

    public async Task<LeaveTypeDto> GetTypeAsync(Guid id, CancellationToken ct = default) =>
        (await FindTypeAsync(id, ct)).ToDto();

    public async Task<LeaveTypeDto> CreateTypeAsync(CreateLeaveTypeRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var code = request.Code.Trim().ToUpperInvariant();

        if (await unitOfWork.Leaves.Types.ExistsAsync(
                t => t.TenantId == tenantId && t.Code.ToUpper() == code, ct))
            throw new ConflictException($"A leave type with code '{code}' already exists");

        var type = new LeaveType
        {
            TenantId = tenantId,
            Name = request.Name.Trim(),
            Code = code,
            IsPaid = request.IsPaid,
            RequiresApproval = request.RequiresApproval,
            MaxDaysPerRequest = request.MaxDaysPerRequest,
            CarryForward = request.CarryForward,
            Color = string.IsNullOrWhiteSpace(request.Color) ? "#4A90E2" : request.Color.Trim(),
            IsActive = true
        };

        await unitOfWork.Leaves.Types.AddAsync(type, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return type.ToDto();
    }

    public async Task<LeaveTypeDto> UpdateTypeAsync(Guid id, UpdateLeaveTypeRequest request, CancellationToken ct = default)
    {
        var type = await FindTypeAsync(id, ct, tracked: true);
        var code = request.Code.Trim().ToUpperInvariant();

        if (await unitOfWork.Leaves.Types.ExistsAsync(
                t => t.TenantId == type.TenantId && t.Code.ToUpper() == code && t.Id != id, ct))
            throw new ConflictException($"A leave type with code '{code}' already exists");

        type.Name = request.Name.Trim();
        type.Code = code;
        type.IsPaid = request.IsPaid;
        type.RequiresApproval = request.RequiresApproval;
        type.MaxDaysPerRequest = request.MaxDaysPerRequest;
        type.CarryForward = request.CarryForward;
        type.Color = string.IsNullOrWhiteSpace(request.Color) ? type.Color : request.Color.Trim();
        type.IsActive = request.IsActive;
        type.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return type.ToDto();
    }

    public async Task<OperationResult> DeleteTypeAsync(Guid id, CancellationToken ct = default)
    {
        var type = await FindTypeAsync(id, ct, tracked: true);

        if (await unitOfWork.Leaves.ExistsAsync(r => r.TenantId == type.TenantId && r.LeaveTypeId == id, ct))
            throw new BusinessRuleException("Leave requests already reference this type; deactivate it instead");

        unitOfWork.Leaves.Types.Remove(type);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Leave type deleted");
    }

    // ------------------------------------------------------------ policies

    public async Task<IReadOnlyList<LeavePolicyDto>> GetPoliciesAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var policies = await unitOfWork.Leaves.Policies.Query()
            .Where(p => p.TenantId == tenantId)
            .Include(p => p.LeaveType)
            .OrderBy(p => p.Name)
            .ToListAsync(ct);

        return policies.Select(p => p.ToDto()).ToList();
    }

    public async Task<LeavePolicyDto> CreatePolicyAsync(CreateLeavePolicyRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        await FindTypeAsync(request.LeaveTypeId, ct);
        await EnsureDepartmentAsync(tenantId, request.DepartmentId, ct);

        if (await unitOfWork.Leaves.Policies.ExistsAsync(
                p => p.TenantId == tenantId &&
                     p.LeaveTypeId == request.LeaveTypeId &&
                     p.DepartmentId == request.DepartmentId &&
                     p.Name.ToLower() == request.Name.Trim().ToLower(), ct))
            throw new ConflictException("An equivalent leave policy already exists");

        var policy = new LeavePolicy
        {
            TenantId = tenantId,
            Name = request.Name.Trim(),
            LeaveTypeId = request.LeaveTypeId,
            AnnualEntitlement = request.AnnualEntitlement,
            AccrualFrequency = request.AccrualFrequency,
            MaxCarryForwardDays = request.MaxCarryForwardDays,
            DepartmentId = request.DepartmentId,
            IsDefault = request.IsDefault,
            IsActive = true
        };

        await unitOfWork.Leaves.Policies.AddAsync(policy, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return await MapPolicyAsync(tenantId, policy.Id, ct);
    }

    public async Task<LeavePolicyDto> UpdatePolicyAsync(Guid id, UpdateLeavePolicyRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var policy = await unitOfWork.Leaves.Policies.Query(false)
            .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Leave policy not found");

        await EnsureDepartmentAsync(tenantId, request.DepartmentId, ct);

        policy.Name = request.Name.Trim();
        policy.AnnualEntitlement = request.AnnualEntitlement;
        policy.AccrualFrequency = request.AccrualFrequency;
        policy.MaxCarryForwardDays = request.MaxCarryForwardDays;
        policy.DepartmentId = request.DepartmentId;
        policy.IsDefault = request.IsDefault;
        policy.IsActive = request.IsActive;
        policy.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await MapPolicyAsync(tenantId, id, ct);
    }

    public async Task<OperationResult> DeletePolicyAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var policy = await unitOfWork.Leaves.Policies.Query(false)
            .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Leave policy not found");

        unitOfWork.Leaves.Policies.Remove(policy);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Leave policy deleted");
    }

    // ------------------------------------------------------------ balances

    public async Task<IReadOnlyList<LeaveBalanceDto>> GetBalancesAsync(Guid? employeeId, int? year, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var targetYear = year ?? clock.Today.Year;

        IQueryable<LeaveBalance> balances = unitOfWork.Leaves.Balances.Query()
            .Where(b => b.TenantId == tenantId && b.Year == targetYear)
            .Include(b => b.Employee)
            .Include(b => b.LeaveType);

        if (employeeId is { } filterEmployeeId)
        {
            balances = balances.Where(b => b.EmployeeId == filterEmployeeId);
        }

        var items = await balances.OrderBy(b => b.EmployeeId).ThenBy(b => b.LeaveTypeId).ToListAsync(ct);
        return items.Select(b => b.ToDto()).ToList();
    }

    public async Task<LeaveBalanceDto> AllocateBalanceAsync(AllocateLeaveBalanceRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        await EnsureEmployeeAsync(tenantId, request.EmployeeId, ct);
        await FindTypeAsync(request.LeaveTypeId, ct);

        var year = request.Year <= 0 ? clock.Today.Year : request.Year;

        var balance = await unitOfWork.Leaves.GetBalanceAsync(request.EmployeeId, request.LeaveTypeId, year, ct);
        if (balance is null)
        {
            balance = new LeaveBalance
            {
                TenantId = tenantId,
                EmployeeId = request.EmployeeId,
                LeaveTypeId = request.LeaveTypeId,
                Year = year
            };
            await unitOfWork.Leaves.Balances.AddAsync(balance, ct);
        }

        balance.EntitledDays = request.EntitledDays;
        balance.CarriedForwardDays = request.CarriedForwardDays;
        balance.AdjustedDays = request.AdjustedDays;
        balance.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);

        var stored = await unitOfWork.Leaves.Balances.Query()
            .Include(b => b.Employee)
            .Include(b => b.LeaveType)
            .FirstAsync(b => b.Id == balance.Id, ct);

        return stored.ToDto();
    }

    // ------------------------------------------------------------ requests

    public async Task<LeaveRequestDto> ApplyAsync(ApplyLeaveRequest request, Guid? employeeId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var resolvedEmployeeId = await unitOfWork.ResolveEmployeeAsync(currentUser, employeeId, ct);
        var type = await FindTypeAsync(request.LeaveTypeId, ct);

        if (request.EndDate < request.StartDate)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["endDate"] = ["The end date cannot be before the start date"]
            });

        var totalDays = request.StartDate.DayNumber == request.EndDate.DayNumber
            ? 1
            : request.EndDate.DayNumber - request.StartDate.DayNumber + 1;

        if (type.MaxDaysPerRequest is { } max && totalDays > max)
            throw new BusinessRuleException($"{type.Name} allows at most {max} day(s) per request");

        var overlap = await unitOfWork.Leaves.ExistsAsync(
            l => l.TenantId == tenantId &&
                 l.EmployeeId == resolvedEmployeeId &&
                 (l.Status == LeaveRequestStatus.Pending || l.Status == LeaveRequestStatus.Approved) &&
                 l.StartDate <= request.EndDate && l.EndDate >= request.StartDate, ct);

        if (overlap)
            throw new ConflictException("You already have a leave request covering those dates");

        var year = request.StartDate.Year;
        var balance = await unitOfWork.Leaves.GetBalanceAsync(resolvedEmployeeId, request.LeaveTypeId, year, ct);
        var remaining = balance?.AvailableDays ?? 0;

        if (balance is not null && totalDays > remaining)
            throw new BusinessRuleException(
                $"Insufficient {type.Name} balance: {remaining:0.##} day(s) available, {totalDays} requested");

        var leaveRequest = new LeaveRequest
        {
            TenantId = tenantId,
            EmployeeId = resolvedEmployeeId,
            LeaveTypeId = request.LeaveTypeId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            TotalDays = totalDays,
            Reason = request.Reason.Trim(),
            ContactNumber = request.ContactNumber,
            HandoverToEmployeeId = request.HandoverToEmployeeId,
            Status = type.RequiresApproval ? LeaveRequestStatus.Pending : LeaveRequestStatus.Approved,
            AppliedAt = clock.UtcNow
        };

        await unitOfWork.Leaves.AddAsync(leaveRequest, ct);

        if (!type.RequiresApproval)
            await AdjustBalanceAsync(tenantId, resolvedEmployeeId, request.LeaveTypeId, year, totalDays, ct);

        await unitOfWork.SaveChangesAsync(ct);

        return await MapRequestAsync(tenantId, leaveRequest.Id, ct);
    }

    public async Task<IReadOnlyList<LeaveRequestDto>> GetMyAsync(Guid? employeeId, int? year, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var resolvedEmployeeId = await unitOfWork.ResolveEmployeeAsync(currentUser, employeeId, ct);

        var requests = unitOfWork.Leaves.Query()
            .Where(l => l.TenantId == tenantId && l.EmployeeId == resolvedEmployeeId)
            .Include(l => l.Employee)
            .Include(l => l.LeaveType)
            .AsQueryable();

        if (year is { } yearFilter)
            requests = requests.Where(l => l.StartDate.Year == yearFilter);

        var items = await requests
            .OrderByDescending(l => l.StartDate)
            .ToListAsync(ct);

        return items.Select(l => l.ToDto()).ToList();
    }

    public async Task<PagedResult<LeaveRequestDto>> GetPagedAsync(LeaveQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var requests = unitOfWork.Leaves.Query()
            .Where(l => l.TenantId == tenantId)
            .Include(l => l.Employee)
            .Include(l => l.LeaveType)
            .AsQueryable();

        if (query.EmployeeId is { } employeeFilter)
            requests = requests.Where(l => l.EmployeeId == employeeFilter);

        if (query.LeaveTypeId is { } typeFilter)
            requests = requests.Where(l => l.LeaveTypeId == typeFilter);

        if (query.Status is { } status)
            requests = requests.Where(l => l.Status == status);

        if (query.Year is { } year)
            requests = requests.Where(l => l.StartDate.Year == year);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            requests = requests.Where(l =>
                l.Reason.ToLower().Contains(term) ||
                l.Employee!.FirstName.ToLower().Contains(term) ||
                l.Employee!.LastName.ToLower().Contains(term));
        }

        var paged = await requests
            .OrderByDescending(l => l.AppliedAt)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return paged.Map(l => l.ToDto());
    }

    public async Task<LeaveRequestDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        return await MapRequestAsync(tenantId, id, ct);
    }

    public async Task<LeaveRequestDto> ReviewAsync(Guid id, ReviewLeaveRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var leaveRequest = await unitOfWork.Leaves.Query(false)
            .FirstOrDefaultAsync(l => l.Id == id && l.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Leave request not found");

        if (leaveRequest.Status != LeaveRequestStatus.Pending)
            throw new BusinessRuleException("Only pending requests can be reviewed");

        var status = (request.Status ?? string.Empty).Trim().ToLowerInvariant();
        if (status is not ("approve" or "approved" or "reject" or "rejected"))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["status"] = ["Status must be 'approve' or 'reject'"]
            });

        var approve = status.StartsWith("approve");

        if (approve)
        {
            var year = leaveRequest.StartDate.Year;
            var balance = await unitOfWork.Leaves.GetBalanceAsync(
                leaveRequest.EmployeeId, leaveRequest.LeaveTypeId, year, ct);

            if (balance is not null && leaveRequest.TotalDays > balance.AvailableDays)
                throw new BusinessRuleException(
                    $"Insufficient balance for approval: {balance.AvailableDays:0.##} day(s) available");

            await AdjustBalanceAsync(tenantId, leaveRequest.EmployeeId, leaveRequest.LeaveTypeId, year, leaveRequest.TotalDays, ct);
            leaveRequest.Status = LeaveRequestStatus.Approved;
            leaveRequest.RejectionReason = null;
        }
        else
        {
            leaveRequest.Status = LeaveRequestStatus.Rejected;
            leaveRequest.RejectionReason = request.RejectionReason;
        }

        leaveRequest.ReviewedAt = clock.UtcNow;
        leaveRequest.ReviewedByUserId = currentUser.UserId;
        leaveRequest.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await MapRequestAsync(tenantId, id, ct);
    }

    public async Task<LeaveRequestDto> CancelAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var leaveRequest = await unitOfWork.Leaves.Query(false)
            .FirstOrDefaultAsync(l => l.Id == id && l.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Leave request not found");

        if (leaveRequest.Status is LeaveRequestStatus.Cancelled or LeaveRequestStatus.Rejected)
            throw new BusinessRuleException("This request is already closed");

        if (leaveRequest.Status == LeaveRequestStatus.Approved)
        {
            var year = leaveRequest.StartDate.Year;
            var balance = await unitOfWork.Leaves.GetBalanceAsync(
                leaveRequest.EmployeeId, leaveRequest.LeaveTypeId, year, ct);

            if (balance is not null)
            {
                balance.UsedDays = Math.Max(0, balance.UsedDays - leaveRequest.TotalDays);
                balance.UpdatedAt = clock.UtcNow;
            }
        }

        leaveRequest.Status = LeaveRequestStatus.Cancelled;
        leaveRequest.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await MapRequestAsync(tenantId, id, ct);
    }

    // ------------------------------------------------------------ helpers

    private async Task<LeaveType> FindTypeAsync(Guid id, CancellationToken ct, bool tracked = false)
    {
        var tenantId = currentUser.RequireTenantId();
        var query = tracked ? unitOfWork.Leaves.Types.Query(false) : unitOfWork.Leaves.Types.Query();

        return await query.FirstOrDefaultAsync(t => t.Id == id && t.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Leave type not found");
    }

    private async Task<LeaveRequestDto> MapRequestAsync(Guid tenantId, Guid id, CancellationToken ct)
    {
        var leaveRequest = await unitOfWork.Leaves.Query()
            .Include(l => l.Employee)
            .Include(l => l.LeaveType)
            .FirstOrDefaultAsync(l => l.Id == id && l.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Leave request not found");

        return leaveRequest.ToDto();
    }

    private async Task<LeavePolicyDto> MapPolicyAsync(Guid tenantId, Guid id, CancellationToken ct)
    {
        var policy = await unitOfWork.Leaves.Policies.Query()
            .Include(p => p.LeaveType)
            .FirstAsync(p => p.Id == id && p.TenantId == tenantId, ct);

        return policy.ToDto();
    }

    private async Task AdjustBalanceAsync(
        Guid tenantId, Guid employeeId, Guid leaveTypeId, int year, double days, CancellationToken ct)
    {
        var balance = await unitOfWork.Leaves.GetBalanceAsync(employeeId, leaveTypeId, year, ct);
        if (balance is null)
        {
            var policy = await unitOfWork.Leaves.Policies.Query()
                .Where(p => p.TenantId == tenantId && p.LeaveTypeId == leaveTypeId && p.IsActive)
                .OrderByDescending(p => p.IsDefault)
                .FirstOrDefaultAsync(ct);

            balance = new LeaveBalance
            {
                TenantId = tenantId,
                EmployeeId = employeeId,
                LeaveTypeId = leaveTypeId,
                Year = year,
                EntitledDays = policy?.AnnualEntitlement ?? 0
            };
            await unitOfWork.Leaves.Balances.AddAsync(balance, ct);
        }

        balance.UsedDays += days;
        balance.UpdatedAt = clock.UtcNow;
    }

    private async Task EnsureEmployeeAsync(Guid tenantId, Guid employeeId, CancellationToken ct)
    {
        if (!await unitOfWork.Organization.ExistsAsync(e => e.Id == employeeId && e.TenantId == tenantId, ct))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["employeeId"] = ["Employee was not found in this workspace"]
            });
    }

    private async Task EnsureDepartmentAsync(Guid tenantId, Guid? departmentId, CancellationToken ct)
    {
        if (departmentId is not { } id)
            return;

        if (!await unitOfWork.Organization.Departments.ExistsAsync(d => d.Id == id && d.TenantId == tenantId, ct))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["departmentId"] = ["Department was not found in this workspace"]
            });
    }
}
