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

public sealed class AttendanceService(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock) : IAttendanceService
{
    // ------------------------------------------------------------ punch clock

    public async Task<AttendanceRecordDto> PunchAsync(PunchRequest request, Guid? employeeId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var resolvedEmployeeId = await unitOfWork.ResolveEmployeeAsync(currentUser, employeeId, ct);
        var employee = await unitOfWork.Organization.Query()
            .Include(e => e.Department)
            .FirstAsync(e => e.Id == resolvedEmployeeId, ct);

        var action = (request.Action ?? string.Empty).Trim().ToLowerInvariant();
        if (action is not ("in" or "out"))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["action"] = ["Action must be 'in' or 'out'"]
            });

        var today = clock.Today;
        var policy = await ResolvePolicyAsync(tenantId, employee.DepartmentId, ct);
        var record = await unitOfWork.Attendance.GetForDayAsync(resolvedEmployeeId, today, ct);

        if (action == "in")
        {
            if (record?.ClockIn is not null)
                throw new ConflictException("You have already clocked in today");

            var now = clock.UtcNow;
            if (record is null)
            {
                record = new AttendanceRecord
                {
                    TenantId = tenantId,
                    EmployeeId = resolvedEmployeeId,
                    Date = today,
                    PolicyId = policy?.Id
                };
                await unitOfWork.Attendance.AddAsync(record, ct);
            }

            record.ClockIn = now;
            record.WorkMode = request.WorkMode ?? WorkMode.Office;
            record.IpAddress = currentUser.IpAddress;
            record.Notes = request.Notes;
            record.Status = IsLate(now, policy) ? AttendanceStatus.Late
                : record.WorkMode == WorkMode.Remote ? AttendanceStatus.Remote
                : AttendanceStatus.Present;
            record.UpdatedAt = clock.UtcNow;
        }
        else
        {
            if (record?.ClockIn is null)
                throw new BusinessRuleException("Clock in before clocking out");

            if (record.ClockOut is not null)
                throw new ConflictException("You have already clocked out today");

            var now = clock.UtcNow;
            record.ClockOut = now;
            record.TotalMinutes = (int)Math.Max(0, (now - record.ClockIn.Value).TotalMinutes);
            record.IpAddress ??= currentUser.IpAddress;
            record.Notes ??= request.Notes;

            var hours = record.TotalMinutes / 60d;
            if (policy is not null && hours < policy.HalfDayHours)
                record.Status = AttendanceStatus.HalfDay;
            else if (record.Status == AttendanceStatus.Remote)
                record.Status = AttendanceStatus.Remote;
            else if (IsLate(record.ClockIn.Value, policy))
                record.Status = AttendanceStatus.Late;
            else if (policy is not null && hours < policy.MinimumHours)
                record.Status = AttendanceStatus.HalfDay;

            record.UpdatedAt = clock.UtcNow;
        }

        await unitOfWork.SaveChangesAsync(ct);
        return await MapRecordAsync(tenantId, record.Id, ct);
    }

    public async Task<AttendanceTodayDto> GetTodayAsync(Guid? employeeId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var resolvedEmployeeId = await unitOfWork.ResolveEmployeeAsync(currentUser, employeeId, ct);
        var employee = await unitOfWork.Organization.Query()
            .FirstAsync(e => e.Id == resolvedEmployeeId, ct);

        var policy = await ResolvePolicyAsync(tenantId, employee.DepartmentId, ct);
        var record = await unitOfWork.Attendance.GetForDayAsync(resolvedEmployeeId, clock.Today, ct);

        AttendanceRecordDto? dto = null;
        if (record is not null)
            dto = await MapRecordAsync(tenantId, record.Id, ct);

        return new AttendanceTodayDto(
            dto,
            record?.ClockIn is not null && record.ClockOut is null,
            policy?.Name,
            policy?.WorkStartTime.ToString("HH:mm"),
            policy?.WorkEndTime.ToString("HH:mm"));
    }

    public async Task<PagedResult<AttendanceRecordDto>> GetPagedAsync(AttendanceQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var records = unitOfWork.Attendance.Query()
            .Where(a => a.TenantId == tenantId);

        if (query.EmployeeId is { } employeeFilter)
            records = records.Where(a => a.EmployeeId == employeeFilter);

        if (query.DepartmentId is { } departmentId)
            records = records.Where(a => a.Employee!.DepartmentId == departmentId);

        if (query.FromDate is { } from)
            records = records.Where(a => a.Date >= from);

        if (query.ToDate is { } to)
            records = records.Where(a => a.Date <= to);

        if (query.Status is { } status)
            records = records.Where(a => a.Status == status);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            records = records.Where(a =>
                a.Employee!.FirstName.ToLower().Contains(term) ||
                a.Employee!.LastName.ToLower().Contains(term) ||
                a.Employee!.EmployeeCode.ToLower().Contains(term));
        }

        var paged = await records
            .OrderByDescending(a => a.Date)
            .ThenByDescending(a => a.ClockIn)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        var ids = paged.Items.Select(a => a.Id).ToList();
        var hydrated = await HydrateAsync(tenantId, ids, ct);

        return new PagedResult<AttendanceRecordDto>(
            paged.Items.Select(a => hydrated.GetValueOrDefault(a.Id, a.ToDto())).ToList(),
            paged.Page, paged.PageSize, paged.TotalCount);
    }

    public async Task<AttendanceSummaryDto> GetSummaryAsync(Guid? employeeId, int year, int month, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var resolvedEmployeeId = await unitOfWork.ResolveEmployeeAsync(currentUser, employeeId, ct);

        var normalizedYear = year <= 0 ? clock.Today.Year : year;
        var normalizedMonth = month is < 1 or > 12 ? clock.Today.Month : month;

        var from = new DateOnly(normalizedYear, normalizedMonth, 1);
        var to = from.AddMonths(1).AddDays(-1);

        var records = await unitOfWork.Attendance
            .GetRangeAsync(resolvedEmployeeId, from, to, ct);

        var leaves = await unitOfWork.Leaves.Query()
            .Where(l => l.TenantId == tenantId &&
                        l.EmployeeId == resolvedEmployeeId &&
                        l.Status == LeaveRequestStatus.Approved &&
                        l.StartDate <= to && l.EndDate >= from)
            .ToListAsync(ct);

        var policy = await ResolvePolicyAsync(tenantId, null, ct);
        var weekendDays = ParseWeekend(policy?.WeekendDays);

        var days = new List<AttendanceDayDto>();
        var present = 0;
        var late = 0;
        var absent = 0;
        var leaveDays = 0;
        var totalHours = 0d;
        var overtimeHours = 0d;
        var workingDays = 0;

        for (var date = from; date <= to; date = date.AddDays(1))
        {
            var record = records.FirstOrDefault(r => r.Date == date);
            var onLeave = leaves.Any(l => l.StartDate <= date && l.EndDate >= date);
            var isWeekend = weekendDays.Contains(date.DayOfWeek);
            var isFuture = date > clock.Today;

            if (!isWeekend && !isFuture)
                workingDays++;

            string status;
            if (record is not null)
            {
                status = record.Status.ToString();
                if (record.Status is AttendanceStatus.Present or AttendanceStatus.Late or AttendanceStatus.Remote)
                    present++;
                if (record.Status == AttendanceStatus.Late)
                    late++;
                if (record.Status == AttendanceStatus.HalfDay)
                    present++;

                var hours = record.TotalMinutes / 60d;
                totalHours += hours;
                if (policy is not null && hours > policy.MinimumHours)
                    overtimeHours += hours - policy.MinimumHours;
            }
            else if (onLeave)
            {
                status = AttendanceStatus.OnLeave.ToString();
                leaveDays++;
            }
            else if (isWeekend)
            {
                status = AttendanceStatus.Weekend.ToString();
            }
            else if (!isFuture)
            {
                status = AttendanceStatus.Absent.ToString();
                absent++;
            }
            else
            {
                status = "Upcoming";
            }

            days.Add(new AttendanceDayDto(
                date,
                Math.Round(record?.TotalMinutes / 60d ?? 0, 2),
                status,
                record?.ClockIn,
                record?.ClockOut,
                record?.WorkMode.ToString() ?? WorkMode.Office.ToString()));
        }

        var attendanceRate = workingDays == 0
            ? 0
            : Math.Round(Math.Min(100, (present + leaveDays) * 100d / workingDays), 2);

        return new AttendanceSummaryDto(
            resolvedEmployeeId,
            normalizedYear,
            normalizedMonth,
            days.Count,
            present,
            late,
            absent,
            leaveDays,
            Math.Round(totalHours, 2),
            Math.Round(overtimeHours, 2),
            attendanceRate,
            days);
    }

    public async Task<IReadOnlyList<AttendanceDayDto>> GetHeatmapAsync(Guid? employeeId, int year, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var resolvedEmployeeId = await unitOfWork.ResolveEmployeeAsync(currentUser, employeeId, ct);

        var normalizedYear = year <= 0 ? clock.Today.Year : year;
        var from = new DateOnly(normalizedYear, 1, 1);
        var to = new DateOnly(normalizedYear, 12, 31);

        var records = await unitOfWork.Attendance.GetRangeAsync(resolvedEmployeeId, from, to, ct);
        var map = records.GroupBy(r => r.Date).ToDictionary(g => g.Key, g => g.First());

        var result = new List<AttendanceDayDto>();
        for (var date = from; date <= to; date = date.AddDays(1))
        {
            var record = map.GetValueOrDefault(date);
            result.Add(new AttendanceDayDto(
                date,
                Math.Round(record?.TotalMinutes / 60d ?? 0, 2),
                record?.Status.ToString() ?? (date > clock.Today ? "Upcoming" : "Absent"),
                record?.ClockIn,
                record?.ClockOut,
                record?.WorkMode.ToString() ?? WorkMode.Office.ToString()));
        }

        return result;
    }

    public async Task<OrgAttendanceOverviewDto> GetOrgOverviewAsync(DateOnly? date, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var target = date ?? clock.Today;

        var totalEmployees = await unitOfWork.Organization.CountAsync(
            e => e.TenantId == tenantId && !e.IsDeleted && e.Status != EmployeeStatus.Terminated && e.Status != EmployeeStatus.Resigned, ct);

        var records = await HydrateQuery(tenantId)
            .Where(a => a.Date == target)
            .OrderBy(a => a.Employee!.FirstName)
            .ToListAsync(ct);

        var leaveEmployeeIds = await unitOfWork.Leaves.Query()
            .Where(l => l.TenantId == tenantId &&
                        l.Status == LeaveRequestStatus.Approved &&
                        l.StartDate <= target && l.EndDate >= target)
            .Select(l => l.EmployeeId)
            .Distinct()
            .ToListAsync(ct);

        var present = records.Count(r => r.Status is AttendanceStatus.Present or AttendanceStatus.Remote);
        var late = records.Count(r => r.Status == AttendanceStatus.Late);
        var remote = records.Count(r => r.WorkMode == WorkMode.Remote);
        var onLeave = leaveEmployeeIds.Count;

        return new OrgAttendanceOverviewDto(
            target,
            totalEmployees,
            present,
            late,
            Math.Max(0, totalEmployees - records.Count - onLeave),
            onLeave,
            remote,
            records.Select(r => r.ToDto()).ToList());
    }

    public async Task<AttendanceRecordDto> CorrectAsync(Guid recordId, CorrectAttendanceRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var record = await unitOfWork.Attendance.Query(false)
            .FirstOrDefaultAsync(a => a.Id == recordId && a.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Attendance record not found");

        if (request.ClockIn is { } clockIn)
            record.ClockIn = clockIn;

        if (request.ClockOut is { } clockOut)
            record.ClockOut = clockOut;

        if (record.ClockIn is { } start && record.ClockOut is { } end)
            record.TotalMinutes = (int)Math.Max(0, (end - start).TotalMinutes);

        if (request.Status is { } status)
            record.Status = status;

        if (request.Notes is not null)
            record.Notes = request.Notes;

        record.IsRegularized = true;
        record.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await MapRecordAsync(tenantId, record.Id, ct);
    }

    // ------------------------------------------------------------ policies

    public async Task<IReadOnlyList<AttendancePolicyDto>> GetPoliciesAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var policies = await unitOfWork.Attendance.Policies.Query()
            .Where(p => p.TenantId == tenantId)
            .OrderByDescending(p => p.IsDefault)
            .ThenBy(p => p.Name)
            .ToListAsync(ct);

        return policies.Select(p => p.ToDto()).ToList();
    }

    public async Task<AttendancePolicyDto> GetPolicyAsync(Guid id, CancellationToken ct = default) =>
        (await FindPolicyAsync(id, ct)).ToDto();

    public async Task<AttendancePolicyDto> CreatePolicyAsync(CreateAttendancePolicyRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        if (await unitOfWork.Attendance.Policies.ExistsAsync(
                p => p.TenantId == tenantId && p.Name.ToLower() == request.Name.Trim().ToLower(), ct))
            throw new ConflictException($"An attendance policy named '{request.Name.Trim()}' already exists");

        await EnsureDepartmentAsync(tenantId, request.DepartmentId, ct);

        var policy = new AttendancePolicy
        {
            TenantId = tenantId,
            Name = request.Name.Trim(),
            DepartmentId = request.DepartmentId,
            WorkStartTime = request.WorkStartTime,
            WorkEndTime = request.WorkEndTime,
            GraceMinutes = request.GraceMinutes,
            MinimumHours = request.MinimumHours,
            HalfDayHours = request.HalfDayHours,
            WeekendDays = string.IsNullOrWhiteSpace(request.WeekendDays) ? "Saturday,Sunday" : request.WeekendDays.Trim(),
            AllowRemote = request.AllowRemote,
            IpRestricted = request.IpRestricted,
            IsDefault = request.IsDefault,
            IsActive = true
        };

        await unitOfWork.Attendance.Policies.AddAsync(policy, ct);

        if (policy.IsDefault)
            await ClearOtherDefaultsAsync(tenantId, policy.Id, ct);

        await unitOfWork.SaveChangesAsync(ct);
        return policy.ToDto();
    }

    public async Task<AttendancePolicyDto> UpdatePolicyAsync(Guid id, UpdateAttendancePolicyRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var policy = await unitOfWork.Attendance.Policies.Query(false)
            .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Attendance policy not found");

        await EnsureDepartmentAsync(tenantId, request.DepartmentId, ct);

        policy.Name = request.Name.Trim();
        policy.DepartmentId = request.DepartmentId;
        policy.WorkStartTime = request.WorkStartTime;
        policy.WorkEndTime = request.WorkEndTime;
        policy.GraceMinutes = request.GraceMinutes;
        policy.MinimumHours = request.MinimumHours;
        policy.HalfDayHours = request.HalfDayHours;
        policy.WeekendDays = string.IsNullOrWhiteSpace(request.WeekendDays) ? policy.WeekendDays : request.WeekendDays.Trim();
        policy.AllowRemote = request.AllowRemote;
        policy.IpRestricted = request.IpRestricted;
        policy.IsDefault = request.IsDefault;
        policy.IsActive = request.IsActive;
        policy.UpdatedAt = clock.UtcNow;

        if (policy.IsDefault)
            await ClearOtherDefaultsAsync(tenantId, policy.Id, ct);

        await unitOfWork.SaveChangesAsync(ct);
        return policy.ToDto();
    }

    public async Task<OperationResult> DeletePolicyAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var policy = await unitOfWork.Attendance.Policies.Query(false)
            .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Attendance policy not found");

        if (policy.IsDefault)
            throw new BusinessRuleException("Assign another default policy before deleting this one");

        unitOfWork.Attendance.Policies.Remove(policy);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Attendance policy deleted");
    }

    // ------------------------------------------------------------ regularizations

    public async Task<PagedResult<RegularizationDto>> GetRegularizationsAsync(
        PageQuery query, RequestDecision? status, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var requests = unitOfWork.Attendance.Regularizations.Query()
            .Where(r => r.TenantId == tenantId);

        if (status is { } decision)
            requests = requests.Where(r => r.Status == decision);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            requests = requests.Where(r => r.Reason.ToLower().Contains(term));
        }

        var paged = await requests
            .OrderByDescending(r => r.CreatedAt)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        if (paged.Items.Count == 0)
            return new PagedResult<RegularizationDto>([], paged.Page, paged.PageSize, paged.TotalCount);

        var employeeIds = paged.Items.Select(r => r.EmployeeId).Distinct().ToList();
        var names = await unitOfWork.Organization.Query()
            .Where(e => employeeIds.Contains(e.Id))
            .Select(e => new { e.Id, e.FirstName, e.LastName })
            .ToDictionaryAsync(e => e.Id, e => (e.FirstName + " " + e.LastName).Trim(), ct);

        return paged.Map(r => r.ToDto(names.GetValueOrDefault(r.EmployeeId) ?? string.Empty));
    }

    public async Task<RegularizationDto> CreateRegularizationAsync(CreateRegularizationRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var employeeId = await unitOfWork.ResolveEmployeeAsync(currentUser, null, ct);

        if (request.RequestedClockIn is null && request.RequestedClockOut is null)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["requestedClockIn"] = ["Provide the corrected clock in and/or clock out time"]
            });

        var existing = await unitOfWork.Attendance.Regularizations.ExistsAsync(
            r => r.TenantId == tenantId &&
                 r.EmployeeId == employeeId &&
                 r.Date == request.Date &&
                 r.Status == RequestDecision.Pending, ct);

        if (existing)
            throw new ConflictException("A pending regularization already exists for that date");

        var record = await unitOfWork.Attendance.GetForDayAsync(employeeId, request.Date, ct);

        var regularization = new RegularizationRequest
        {
            TenantId = tenantId,
            EmployeeId = employeeId,
            AttendanceRecordId = record?.Id,
            Date = request.Date,
            RequestedClockIn = request.RequestedClockIn,
            RequestedClockOut = request.RequestedClockOut,
            Reason = request.Reason.Trim(),
            Status = RequestDecision.Pending
        };

        await unitOfWork.Attendance.Regularizations.AddAsync(regularization, ct);
        await unitOfWork.SaveChangesAsync(ct);

        var employee = await unitOfWork.Organization.Query()
            .FirstAsync(e => e.Id == employeeId, ct);

        return regularization.ToDto(employee.FullName);
    }

    public async Task<RegularizationDto> ReviewRegularizationAsync(Guid id, ReviewRegularizationRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var regularization = await unitOfWork.Attendance.Regularizations.Query(false)
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Regularization request not found");

        if (regularization.Status != RequestDecision.Pending)
            throw new BusinessRuleException("This regularization has already been reviewed");

        var decision = (request.Decision ?? string.Empty).Trim().ToLowerInvariant();
        if (decision is not ("approve" or "approved" or "reject" or "rejected"))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["decision"] = ["Decision must be 'approve' or 'reject'"]
            });

        var approved = decision.StartsWith("approve");
        regularization.Status = approved ? RequestDecision.Approved : RequestDecision.Rejected;
        regularization.ReviewComment = request.Comment;
        regularization.ReviewedAt = clock.UtcNow;
        regularization.ReviewedByUserId = currentUser.UserId;
        regularization.UpdatedAt = clock.UtcNow;

        if (approved)
        {
            var record = regularization.AttendanceRecordId is { } recordId
                ? await unitOfWork.Attendance.FindAsync(recordId, ct)
                : await unitOfWork.Attendance.GetForDayAsync(regularization.EmployeeId, regularization.Date, ct);

            if (record is null)
            {
                record = new AttendanceRecord
                {
                    TenantId = tenantId,
                    EmployeeId = regularization.EmployeeId,
                    Date = regularization.Date
                };
                await unitOfWork.Attendance.AddAsync(record, ct);
            }

            if (regularization.RequestedClockIn is { } clockIn)
                record.ClockIn = clockIn;

            if (regularization.RequestedClockOut is { } clockOut)
                record.ClockOut = clockOut;

            if (record.ClockIn is { } start && record.ClockOut is { } end)
            {
                record.TotalMinutes = (int)Math.Max(0, (end - start).TotalMinutes);
                record.Status = record.Status == AttendanceStatus.Absent ? AttendanceStatus.Present : record.Status;
            }

            record.IsRegularized = true;
            record.UpdatedAt = clock.UtcNow;
        }

        await unitOfWork.SaveChangesAsync(ct);

        var employeeName = await unitOfWork.Organization.Query()
            .Where(e => e.Id == regularization.EmployeeId)
            .Select(e => e.FirstName + " " + e.LastName)
            .FirstOrDefaultAsync(ct) ?? string.Empty;

        return regularization.ToDto(employeeName.Trim());
    }

    // ------------------------------------------------------------ helpers

    private IQueryable<AttendanceRecord> HydrateQuery(Guid tenantId) =>
        unitOfWork.Attendance.Query()
            .Where(a => a.TenantId == tenantId)
            .Include(a => a.Employee!).ThenInclude(e => e.Department);

    private async Task<Dictionary<Guid, AttendanceRecordDto>> HydrateAsync(
        Guid tenantId, List<Guid> ids, CancellationToken ct)
    {
        if (ids.Count == 0)
            return [];

        var records = await HydrateQuery(tenantId)
            .Where(a => ids.Contains(a.Id))
            .ToListAsync(ct);

        return records.ToDictionary(r => r.Id, r => r.ToDto());
    }

    private async Task<AttendanceRecordDto> MapRecordAsync(Guid tenantId, Guid id, CancellationToken ct)
    {
        var record = await HydrateQuery(tenantId)
            .FirstAsync(a => a.Id == id, ct);

        return record.ToDto();
    }

    private async Task<AttendancePolicy?> ResolvePolicyAsync(Guid tenantId, Guid? departmentId, CancellationToken ct)
    {
        if (departmentId is { } deptId)
        {
            var departmental = await unitOfWork.Attendance.Policies.Query()
                .Where(p => p.TenantId == tenantId && p.IsActive && p.DepartmentId == deptId)
                .OrderByDescending(p => p.IsDefault)
                .FirstOrDefaultAsync(ct);

            if (departmental is not null)
                return departmental;
        }

        return await unitOfWork.Attendance.Policies.Query()
            .Where(p => p.TenantId == tenantId && p.IsActive && p.IsDefault)
            .FirstOrDefaultAsync(ct)
            ?? await unitOfWork.Attendance.Policies.Query()
                .Where(p => p.TenantId == tenantId && p.IsActive)
                .OrderBy(p => p.CreatedAt)
                .FirstOrDefaultAsync(ct);
    }

    private static bool IsLate(DateTime clockIn, AttendancePolicy? policy)
    {
        if (policy is null)
            return false;

        var limit = policy.WorkStartTime.AddMinutes(policy.GraceMinutes);
        return TimeOnly.FromDateTime(clockIn.ToLocalTime()) > limit;
    }

    private static HashSet<DayOfWeek> ParseWeekend(string? weekendDays)
    {
        var set = new HashSet<DayOfWeek>();
        if (string.IsNullOrWhiteSpace(weekendDays))
        {
            set.Add(DayOfWeek.Saturday);
            set.Add(DayOfWeek.Sunday);
            return set;
        }

        foreach (var raw in weekendDays.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (Enum.TryParse<DayOfWeek>(raw, true, out var day))
                set.Add(day);
        }

        return set;
    }

    private async Task<AttendancePolicy> FindPolicyAsync(Guid id, CancellationToken ct)
    {
        var tenantId = currentUser.RequireTenantId();
        return await unitOfWork.Attendance.Policies.Query()
            .FirstOrDefaultAsync(p => p.Id == id && p.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Attendance policy not found");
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

    private async Task ClearOtherDefaultsAsync(Guid tenantId, Guid keepId, CancellationToken ct)
    {
        var others = await unitOfWork.Attendance.Policies.Query(false)
            .Where(p => p.TenantId == tenantId && p.IsDefault && p.Id != keepId)
            .ToListAsync(ct);

        foreach (var other in others)
        {
            other.IsDefault = false;
            other.UpdatedAt = clock.UtcNow;
        }
    }
}
