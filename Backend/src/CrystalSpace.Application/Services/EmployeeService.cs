using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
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

/// <summary>
/// Owns the canonical employee identity and lifecycle. Read-side projections for
/// attendance, leave, projects, tasks, time tracking, assets and payroll consume the
/// owning module's repositories; no employee data is duplicated into those modules.
/// </summary>
public sealed class EmployeeService(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock,
    IPasswordHasher passwordHasher,
    IFileStorage fileStorage,
    IFileScanHook fileScanHook,
    EmployeeAccessGuard access) : IEmployeeService
{
    private static readonly JsonSerializerOptions DraftJsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    // ------------------------------------------------------------ directory

    public async Task<PagedResult<EmployeeDirectoryItemDto>> GetPagedAsync(EmployeeQuery query, CancellationToken ct = default)
    {
        var employees = BuildDirectoryQuery(currentUser.RequireTenantId(), query);

        var paged = await SortDirectory(employees, query)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return paged.Map(employee => employee.ToDirectoryDto());
    }

    private IQueryable<Employee> BuildDirectoryQuery(Guid tenantId, EmployeeQuery query)
    {
        var employees = unitOfWork.Organization.Query()
            .Where(employee => employee.TenantId == tenantId)
            .Include(employee => employee.Department)
            .Include(employee => employee.Designation)
            .Include(employee => employee.Manager)
            .AsQueryable();

        if (query.ArchivedOnly == true)
            employees = employees.Where(employee => employee.ArchivedAt != null);
        else if (!query.IncludeArchived)
            employees = employees.Where(employee => employee.ArchivedAt == null);

        if (query.DepartmentId is { } departmentId)
            employees = employees.Where(employee => employee.DepartmentId == departmentId);

        if (query.DesignationId is { } designationId)
            employees = employees.Where(employee => employee.DesignationId == designationId);

        if (query.Status is { } status)
            employees = employees.Where(employee => employee.Status == status);

        if (query.EmploymentType is { } employmentType)
            employees = employees.Where(employee => employee.EmploymentType == employmentType);

        if (query.ManagerId is { } managerId)
            employees = employees.Where(employee => employee.ManagerId == managerId);

        if (!string.IsNullOrWhiteSpace(query.WorkLocation))
        {
            var location = query.WorkLocation.Trim().ToLowerInvariant();
            employees = employees.Where(employee =>
                (employee.WorkLocation != null && employee.WorkLocation.ToLower().Contains(location)) ||
                (employee.OfficeLocation != null && employee.OfficeLocation.ToLower().Contains(location)) ||
                (employee.City != null && employee.City.ToLower().Contains(location)));
        }

        if (query.JoiningFrom is { } joiningFrom)
        {
            var from = UtcTimestamp(joiningFrom);
            employees = employees.Where(employee => employee.DateOfJoining >= from);
        }

        if (query.JoiningTo is { } joiningTo)
        {
            var to = UtcTimestamp(joiningTo.AddDays(1));
            employees = employees.Where(employee => employee.DateOfJoining < to);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            employees = employees.Where(employee =>
                employee.FirstName.ToLower().Contains(term) ||
                employee.LastName.ToLower().Contains(term) ||
                (employee.MiddleName != null && employee.MiddleName.ToLower().Contains(term)) ||
                employee.Email.ToLower().Contains(term) ||
                employee.EmployeeCode.ToLower().Contains(term) ||
                employee.PhoneNumber.ToLower().Contains(term) ||
                (employee.JobTitle != null && employee.JobTitle.ToLower().Contains(term)));
        }

        return employees;
    }

    private static IQueryable<Employee> SortDirectory(IQueryable<Employee> employees, PageQuery query)
    {
        var descending = query.Descending;

        return query.SortBy?.Trim().ToLowerInvariant() switch
        {
            "code" or "employeecode" => descending
                ? employees.OrderByDescending(employee => employee.EmployeeCode)
                : employees.OrderBy(employee => employee.EmployeeCode),
            "joining" or "dateofjoining" => descending
                ? employees.OrderByDescending(employee => employee.DateOfJoining)
                : employees.OrderBy(employee => employee.DateOfJoining),
            "department" => descending
                ? employees.OrderByDescending(employee => employee.Department!.Name).ThenBy(employee => employee.FirstName)
                : employees.OrderBy(employee => employee.Department!.Name).ThenBy(employee => employee.FirstName),
            "designation" => descending
                ? employees.OrderByDescending(employee => employee.Designation!.Title).ThenBy(employee => employee.FirstName)
                : employees.OrderBy(employee => employee.Designation!.Title).ThenBy(employee => employee.FirstName),
            "status" => descending
                ? employees.OrderByDescending(employee => employee.Status).ThenBy(employee => employee.FirstName)
                : employees.OrderBy(employee => employee.Status).ThenBy(employee => employee.FirstName),
            "created" or "createdat" => descending
                ? employees.OrderByDescending(employee => employee.CreatedAt)
                : employees.OrderBy(employee => employee.CreatedAt),
            _ => descending
                ? employees.OrderByDescending(employee => employee.FirstName).ThenByDescending(employee => employee.LastName)
                : employees.OrderBy(employee => employee.FirstName).ThenBy(employee => employee.LastName)
        };
    }

    public async Task<EmployeeDetailsDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var employee = await EmployeesWithLookups(tenantId)
            .FirstOrDefaultAsync(item => item.Id == id, ct)
            ?? throw new NotFoundException("Employee not found");

        return await BuildDetailsAsync(employee, ct);
    }

    public async Task<EmployeeDetailsDto> GetMeAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var employee = await GetCurrentEmployeeAsync(ct)
            ?? throw new NotFoundException("No employee profile is linked to this account");

        if (employee.TenantId != tenantId)
            throw new NotFoundException("No employee profile is linked to this account");

        var loaded = await EmployeesWithLookups(tenantId)
            .FirstOrDefaultAsync(item => item.Id == employee.Id, ct)
            ?? throw new NotFoundException("Employee not found");

        return await BuildDetailsAsync(loaded, ct);
    }

    private async Task<EmployeeDetailsDto> BuildDetailsAsync(Employee employee, CancellationToken ct)
    {
        var currentEmployee = await GetCurrentEmployeeAsync(ct);
        var canViewSensitive = await CanViewSensitiveAsync(employee, currentEmployee, ct);

        EmergencyContactDto? contact = null;
        IReadOnlyList<EmployeeDocumentDto> documents = [];

        if (canViewSensitive)
        {
            var entity = await unitOfWork.Organization.EmergencyContacts.Query()
                .FirstOrDefaultAsync(item => item.EmployeeId == employee.Id, ct);
            contact = entity?.ToDto();

            var documentEntities = await unitOfWork.Organization.Documents.Query()
                .Where(document => document.EmployeeId == employee.Id)
                .OrderByDescending(document => document.CreatedAt)
                .ToListAsync(ct);

            documents = documentEntities.Select(document => document.ToDto()).ToList();
        }

        return new EmployeeDetailsDto(employee.ToDto(), canViewSensitive, contact, documents);
    }

    // ------------------------------------------------------------ creation helpers

    public async Task<NextEmployeeCodeDto> GetNextCodeAsync(CancellationToken ct = default) =>
        new(await NextEmployeeCodeAsync(currentUser.RequireTenantId(), ct));

    public async Task<DuplicateCheckDto> CheckDuplicateAsync(
        string email, string? phoneNumber, Guid? excludeId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        if (!string.IsNullOrWhiteSpace(email))
        {
            var normalized = email.Trim().ToLowerInvariant();
            var match = await unitOfWork.Organization.Query()
                .Where(employee => employee.TenantId == tenantId &&
                                   employee.Email.ToLower() == normalized &&
                                   (excludeId == null || employee.Id != excludeId))
                .Select(employee => new { employee.Id, employee.FirstName, employee.LastName })
                .FirstOrDefaultAsync(ct);

            if (match is not null)
                return new DuplicateCheckDto(true, match.Id, $"{match.FirstName} {match.LastName}".Trim(), "email");
        }

        if (!string.IsNullOrWhiteSpace(phoneNumber))
        {
            var normalizedPhone = phoneNumber.Trim();
            var match = await unitOfWork.Organization.Query()
                .Where(employee => employee.TenantId == tenantId &&
                                   employee.PhoneNumber == normalizedPhone &&
                                   (excludeId == null || employee.Id != excludeId))
                .Select(employee => new { employee.Id, employee.FirstName, employee.LastName })
                .FirstOrDefaultAsync(ct);

            if (match is not null)
                return new DuplicateCheckDto(true, match.Id, $"{match.FirstName} {match.LastName}".Trim(), "phoneNumber");
        }

        return new DuplicateCheckDto(false, null, null, null);
    }

    private async Task<string> NextEmployeeCodeAsync(Guid tenantId, CancellationToken ct)
    {
        const string prefix = "EMP-";

        var codes = await unitOfWork.Organization.Query()
            .Where(employee => employee.TenantId == tenantId && employee.EmployeeCode.StartsWith(prefix))
            .Select(employee => employee.EmployeeCode)
            .ToListAsync(ct);

        var highest = codes
            .Select(code => int.TryParse(code[prefix.Length..], out var parsed) ? parsed : 0)
            .DefaultIfEmpty(0)
            .Max();

        return $"{prefix}{highest + 1:D3}";
    }

    // ------------------------------------------------------------ commands

    public async Task<EmployeeDto> CreateAsync(CreateEmployeeRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        await EnsureLookupsAsync(
            tenantId, request.DepartmentId, request.DesignationId, request.ManagerId,
            null, request.AttendancePolicyId, request.LeavePolicyId, ct);

        var code = string.IsNullOrWhiteSpace(request.EmployeeCode)
            ? await NextEmployeeCodeAsync(tenantId, ct)
            : request.EmployeeCode.Trim();

        if (await unitOfWork.Organization.EmployeeCodeExistsAsync(tenantId, code, ct))
            throw new ConflictException($"Employee code '{code}' is already in use");

        var email = request.Email.Trim().ToLowerInvariant();
        if (await unitOfWork.Organization.GetByEmailAsync(tenantId, email, ct) is not null)
            throw new ConflictException("An employee with this work email already exists");

        var status = request.Status ?? EmployeeStatus.Active;

        Guid? userId = null;
        if (request.CreateLogin)
        {
            if (await unitOfWork.Identity.GetByEmailAsync(email, ct) is not null)
                throw new ConflictException("A login already exists for this work email");

            var role = await unitOfWork.Identity.GetRoleByNameAsync(tenantId, "Employee", ct)
                ?? throw new BusinessRuleException("The default 'Employee' role is missing from this workspace");

            var user = new User
            {
                TenantId = tenantId,
                Email = email,
                PasswordHash = passwordHasher.Hash(
                    string.IsNullOrWhiteSpace(request.TemporaryPassword) ? "Welcome@123" : request.TemporaryPassword),
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                PhoneNumber = request.PhoneNumber.Trim(),
                RoleId = role.Id,
                IsActive = status is not (EmployeeStatus.Exited or EmployeeStatus.Terminated or EmployeeStatus.Suspended)
            };
            await unitOfWork.Identity.AddAsync(user, ct);
            userId = user.Id;
        }

        var employee = new Employee
        {
            TenantId = tenantId,
            UserId = userId,
            EmployeeCode = code,
            FirstName = request.FirstName.Trim(),
            MiddleName = Clean(request.MiddleName),
            LastName = request.LastName.Trim(),
            Email = email,
            PersonalEmail = Clean(request.PersonalEmail),
            PhoneNumber = request.PhoneNumber.Trim(),
            AlternatePhone = Clean(request.AlternatePhone),
            DateOfBirth = request.DateOfBirth,
            Gender = Clean(request.Gender),
            MaritalStatus = Clean(request.MaritalStatus),
            PhotoUrl = Clean(request.PhotoUrl),
            DateOfJoining = request.DateOfJoining,
            EmploymentType = request.EmploymentType,
            Status = status,
            WorkMode = request.WorkMode,
            DepartmentId = request.DepartmentId,
            DesignationId = request.DesignationId,
            JobTitle = Clean(request.JobTitle),
            ManagerId = request.ManagerId,
            WorkLocation = Clean(request.WorkLocation),
            OfficeLocation = Clean(request.OfficeLocation),
            Address = Clean(request.Address),
            PermanentAddress = Clean(request.PermanentAddress),
            City = Clean(request.City),
            Country = Clean(request.Country),
            BankName = Clean(request.BankName),
            BankAccountNumber = Clean(request.BankAccountNumber),
            TaxId = Clean(request.TaxId),
            ProbationPeriodMonths = request.ProbationPeriodMonths,
            NoticePeriodDays = request.NoticePeriodDays,
            WeeklyWorkingDays = request.WeeklyWorkingDays is > 0 and <= 7 ? request.WeeklyWorkingDays.Value : 5,
            AttendancePolicyId = request.AttendancePolicyId,
            LeavePolicyId = request.LeavePolicyId,
            OnboardingStatus = status is EmployeeStatus.Active or EmployeeStatus.Probation
                ? EmploymentOnboardingStatus.Approved
                : EmploymentOnboardingStatus.Draft
        };

        if (request.ProbationPeriodMonths is > 0)
            employee.ProbationEndsAt = UtcTimestamp(DateOnly.FromDateTime(request.DateOfJoining).AddMonths(request.ProbationPeriodMonths.Value));

        if (request.ConfirmationDate is { } confirmationDate)
            employee.ConfirmationDate = confirmationDate;

        await unitOfWork.Organization.AddAsync(employee, ct);
        await AddHistoryAsync(tenantId, employee.Id, "Created", "Employee", null,
            $"Employee {employee.EmployeeCode} created", null, null, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return await MapEmployeeAsync(employee.Id, ct);
    }

    public async Task<EmployeeDto> UpdateAsync(Guid id, UpdateEmployeeRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var employee = await unitOfWork.Organization.Query(false)
            .FirstOrDefaultAsync(item => item.Id == id && item.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Employee not found");

        await EnsureLookupsAsync(
            tenantId, request.DepartmentId, request.DesignationId, request.ManagerId,
            employee.Id, request.AttendancePolicyId, request.LeavePolicyId, ct);

        var email = request.Email.Trim().ToLowerInvariant();
        var duplicate = await unitOfWork.Organization.GetByEmailAsync(tenantId, email, ct);
        if (duplicate is not null && duplicate.Id != employee.Id)
            throw new ConflictException("An employee with this work email already exists");

        var changes = new List<FieldChange>();
        void Diff(string entity, string field, string? previous, string? next, bool sensitive = false)
        {
            if (string.Equals(previous, next, StringComparison.Ordinal))
                return;

            changes.Add(new FieldChange(
                entity, field,
                sensitive ? "changed" : previous,
                sensitive ? "changed" : next));
        }

        var previousDepartment = await DescribeAsync(unitOfWork.Organization.Departments.Query(), employee.DepartmentId, ct);
        var nextDepartment = await DescribeAsync(unitOfWork.Organization.Departments.Query(), request.DepartmentId, ct);
        var previousDesignation = await DescribeAsync(unitOfWork.Organization.Designations.Query(), employee.DesignationId, ct);
        var nextDesignation = await DescribeAsync(unitOfWork.Organization.Designations.Query(), request.DesignationId, ct);
        var previousManager = employee.ManagerId is { } previousManagerId
            ? await DescribeEmployeeAsync(tenantId, previousManagerId, ct)
            : null;
        var nextManager = request.ManagerId is { } nextManagerId
            ? await DescribeEmployeeAsync(tenantId, nextManagerId, ct)
            : null;

        Diff("Personal", "First name", employee.FirstName, request.FirstName.Trim());
        Diff("Personal", "Middle name", employee.MiddleName, Clean(request.MiddleName));
        Diff("Personal", "Last name", employee.LastName, request.LastName.Trim());
        Diff("Personal", "Work email", employee.Email, email);
        Diff("Personal", "Personal email", employee.PersonalEmail, Clean(request.PersonalEmail));
        Diff("Personal", "Phone number", employee.PhoneNumber, request.PhoneNumber.Trim());
        Diff("Personal", "Alternate phone", employee.AlternatePhone, Clean(request.AlternatePhone));
        Diff("Personal", "Date of birth", employee.DateOfBirth?.ToString("yyyy-MM-dd"), request.DateOfBirth?.ToString("yyyy-MM-dd"));
        Diff("Personal", "Gender", employee.Gender, Clean(request.Gender));
        Diff("Personal", "Marital status", employee.MaritalStatus, Clean(request.MaritalStatus));
        Diff("Employment", "Department", previousDepartment, nextDepartment);
        Diff("Employment", "Designation", previousDesignation, nextDesignation);
        Diff("Employment", "Job title", employee.JobTitle, Clean(request.JobTitle));
        Diff("Employment", "Reporting manager", previousManager, nextManager);
        Diff("Employment", "Employment type", employee.EmploymentType.ToString(), request.EmploymentType.ToString());
        Diff("Employment", "Employment status", employee.Status.ToString(), request.Status.ToString());
        Diff("Employment", "Date of joining", employee.DateOfJoining.ToString("yyyy-MM-dd"), request.DateOfJoining.ToString("yyyy-MM-dd"));
        Diff("Work configuration", "Work mode", employee.WorkMode.ToString(), request.WorkMode.ToString());
        var nextWorkingDays = request.WeeklyWorkingDays is > 0 and <= 7
            ? request.WeeklyWorkingDays.Value
            : 5;
        Diff("Work configuration", "Weekly working days", employee.WeeklyWorkingDays.ToString(), nextWorkingDays.ToString());
        Diff("Work configuration", "Work location", employee.WorkLocation, Clean(request.WorkLocation));
        Diff("Personal", "Address", employee.Address, Clean(request.Address), sensitive: true);

        employee.FirstName = request.FirstName.Trim();
        employee.MiddleName = Clean(request.MiddleName);
        employee.LastName = request.LastName.Trim();
        employee.Email = email;
        employee.PersonalEmail = Clean(request.PersonalEmail);
        employee.PhoneNumber = request.PhoneNumber.Trim();
        employee.AlternatePhone = Clean(request.AlternatePhone);
        employee.DateOfBirth = request.DateOfBirth;
        employee.Gender = Clean(request.Gender);
        employee.MaritalStatus = Clean(request.MaritalStatus);
        employee.PhotoUrl = Clean(request.PhotoUrl);
        employee.DateOfJoining = request.DateOfJoining;
        employee.EmploymentType = request.EmploymentType;
        employee.Status = request.Status;
        employee.WorkMode = request.WorkMode;
        employee.DepartmentId = request.DepartmentId;
        employee.DesignationId = request.DesignationId;
        employee.JobTitle = Clean(request.JobTitle);
        employee.ManagerId = request.ManagerId;
        employee.WorkLocation = Clean(request.WorkLocation);
        employee.OfficeLocation = Clean(request.OfficeLocation);
        employee.Address = Clean(request.Address);
        employee.PermanentAddress = Clean(request.PermanentAddress);
        employee.City = Clean(request.City);
        employee.Country = Clean(request.Country);
        employee.ProbationPeriodMonths = request.ProbationPeriodMonths;
        employee.NoticePeriodDays = request.NoticePeriodDays;
        employee.WeeklyWorkingDays = nextWorkingDays;
        employee.AttendancePolicyId = request.AttendancePolicyId;
        employee.LeavePolicyId = request.LeavePolicyId;
        employee.UpdatedAt = clock.UtcNow;

        if (request.ProbationPeriodMonths is > 0)
            employee.ProbationEndsAt = UtcTimestamp(DateOnly.FromDateTime(request.DateOfJoining).AddMonths(request.ProbationPeriodMonths.Value));
        else if (request.ProbationPeriodMonths is null)
            employee.ProbationEndsAt = null;

        employee.ConfirmationDate = request.ConfirmationDate ?? employee.ConfirmationDate;

        await ApplyAccessForStatusAsync(employee, request.Status, ct);

        if (changes.Count == 0)
        {
            await AddHistoryAsync(tenantId, employee.Id, "ProfileViewedThenSaved", "Employee", null,
                "Employee profile saved with no field changes", null, null, ct);
        }
        else
        {
            foreach (var change in changes)
            {
                await AddHistoryAsync(tenantId, employee.Id, "ProfileUpdated", change.Entity, null,
                    $"{change.Field} updated", change.Previous, change.Next, ct);
            }
        }

        await unitOfWork.SaveChangesAsync(ct);
        return await MapEmployeeAsync(employee.Id, ct);
    }

    public async Task<EmployeeDto> ChangeStatusAsync(Guid id, ChangeEmployeeStatusRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var employee = await unitOfWork.Organization.Query(false)
            .FirstOrDefaultAsync(item => item.Id == id && item.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Employee not found");

        if (employee.ArchivedAt.HasValue)
            throw new BusinessRuleException("Restore the employee before changing their status");

        var previous = employee.Status;
        employee.Status = request.Status;
        employee.UpdatedAt = clock.UtcNow;

        if (request.Status is EmployeeStatus.Exited or EmployeeStatus.Terminated or EmployeeStatus.Resigned)
        {
            employee.ExitDate = request.ExitDate ?? UtcTimestamp(clock.Today);
            employee.LastWorkingDay ??= employee.ExitDate;
        }
        else if (request.Status == EmployeeStatus.NoticePeriod)
        {
            employee.ResignationDate ??= UtcTimestamp(clock.Today);
        }
        else
        {
            employee.ExitDate = null;
        }

        await ApplyAccessForStatusAsync(employee, request.Status, ct);

        await AddHistoryAsync(tenantId, employee.Id, "StatusChanged", "Employment", null,
            request.Reason ?? $"Employment status changed from {previous} to {request.Status}",
            previous.ToString(), request.Status.ToString(), ct);

        await unitOfWork.SaveChangesAsync(ct);
        return await MapEmployeeAsync(employee.Id, ct);
    }

    public async Task<EmployeeDto> ArchiveAsync(Guid id, ArchiveEmployeeRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var employee = await unitOfWork.Organization.Query(false)
            .FirstOrDefaultAsync(item => item.Id == id && item.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Employee not found");

        if (employee.ArchivedAt.HasValue)
            throw new BusinessRuleException("This employee is already archived");

        employee.ArchivedAt = clock.UtcNow;
        employee.ArchivedByUserId = currentUser.UserId;
        employee.ArchiveReason = Clean(request.Reason);
        employee.UpdatedAt = clock.UtcNow;

        await AddHistoryAsync(tenantId, employee.Id, "Archived", "Employee", null,
            string.IsNullOrWhiteSpace(request.Reason) ? "Employee record archived" : $"Archived: {request.Reason.Trim()}",
            null, null, ct);

        await unitOfWork.SaveChangesAsync(ct);
        return await MapEmployeeAsync(employee.Id, ct);
    }

    public async Task<EmployeeDto> RestoreAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var employee = await unitOfWork.Organization.Query(false)
            .FirstOrDefaultAsync(item => item.Id == id && item.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Employee not found");

        if (!employee.ArchivedAt.HasValue)
            throw new BusinessRuleException("This employee is not archived");

        employee.ArchivedAt = null;
        employee.ArchivedByUserId = null;
        employee.ArchiveReason = null;
        employee.UpdatedAt = clock.UtcNow;

        await AddHistoryAsync(tenantId, employee.Id, "Restored", "Employee", null,
            "Employee record restored from archive", null, null, ct);

        await unitOfWork.SaveChangesAsync(ct);
        return await MapEmployeeAsync(employee.Id, ct);
    }

    public async Task<BulkEmployeeResultDto> BulkAsync(BulkEmployeeRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        if (request.EmployeeIds.Count == 0)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["employeeIds"] = ["Select at least one employee"]
            });

        var ids = request.EmployeeIds.Distinct().ToList();
        var employees = await unitOfWork.Organization.Query(false)
            .Where(employee => employee.TenantId == tenantId && ids.Contains(employee.Id))
            .ToListAsync(ct);

        var skipped = new List<string>();
        var updated = 0;

        foreach (var id in ids)
        {
            var employee = employees.FirstOrDefault(item => item.Id == id);
            if (employee is null)
            {
                skipped.Add($"Employee {id} was not found");
                continue;
            }

            switch (request.Action)
            {
                case BulkEmployeeAction.Activate:
                    if (employee.ArchivedAt.HasValue)
                    {
                        skipped.Add($"{employee.FullName} is archived");
                        continue;
                    }
                    employee.Status = EmployeeStatus.Active;
                    await ApplyAccessForStatusAsync(employee, EmployeeStatus.Active, ct);
                    break;

                case BulkEmployeeAction.Deactivate:
                    if (employee.ArchivedAt.HasValue)
                    {
                        skipped.Add($"{employee.FullName} is archived");
                        continue;
                    }
                    employee.Status = EmployeeStatus.Suspended;
                    await ApplyAccessForStatusAsync(employee, EmployeeStatus.Suspended, ct);
                    break;

                case BulkEmployeeAction.Archive:
                    if (employee.ArchivedAt.HasValue)
                    {
                        skipped.Add($"{employee.FullName} is already archived");
                        continue;
                    }
                    employee.ArchivedAt = clock.UtcNow;
                    employee.ArchivedByUserId = currentUser.UserId;
                    employee.ArchiveReason = "Archived in bulk";
                    break;

                case BulkEmployeeAction.Restore:
                    if (!employee.ArchivedAt.HasValue)
                    {
                        skipped.Add($"{employee.FullName} is not archived");
                        continue;
                    }
                    employee.ArchivedAt = null;
                    employee.ArchivedByUserId = null;
                    employee.ArchiveReason = null;
                    break;

                default:
                    throw new AppValidationException(new Dictionary<string, string[]>
                    {
                        ["action"] = ["Unsupported bulk action"]
                    });
            }

            employee.UpdatedAt = clock.UtcNow;
            await AddHistoryAsync(tenantId, employee.Id, $"Bulk{request.Action}", "Employee", null,
                $"Bulk action {request.Action}", null, null, ct);
            updated++;
        }

        await unitOfWork.SaveChangesAsync(ct);
        return new BulkEmployeeResultDto(updated, skipped);
    }

    public async Task<ImportEmployeesResultDto> ImportAsync(ImportEmployeesRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var failures = new List<ImportEmployeeFailureDto>();
        var created = 0;
        var row = 0;

        foreach (var entry in request.Employees)
        {
            row++;
            try
            {
                await CreateAsync(entry, ct);
                created++;
            }
            catch (AppException exception)
            {
                failures.Add(new ImportEmployeeFailureDto(row, entry.EmployeeCode, exception.Message));
            }
            catch (Exception exception)
            {
                failures.Add(new ImportEmployeeFailureDto(row, entry.EmployeeCode, exception.Message));
            }
        }

        return new ImportEmployeesResultDto(created, failures.Count, failures);
    }

    public async Task<byte[]> ExportCsvAsync(EmployeeQuery query, CancellationToken ct = default)
    {
        var employees = await SortDirectory(BuildDirectoryQuery(currentUser.RequireTenantId(), query), query)
            .Take(10_000)
            .ToListAsync(ct);

        var builder = new StringBuilder();
        builder.AppendLine("Employee code,Full name,Work email,Phone,Department,Designation,Employment type,Status,Work location,Reporting manager,Date of joining,Profile completion,Archived");

        foreach (var employee in employees)
        {
            builder.AppendLine(string.Join(',',
                Csv(employee.EmployeeCode),
                Csv(employee.FullName),
                Csv(employee.Email),
                Csv(employee.PhoneNumber),
                Csv(employee.Department?.Name),
                Csv(employee.Designation?.Title),
                Csv(employee.EmploymentType.ToString()),
                Csv(employee.Status.ToString()),
                Csv(employee.WorkLocation ?? employee.OfficeLocation),
                Csv(employee.Manager?.FullName),
                Csv(employee.DateOfJoining.ToString("yyyy-MM-dd")),
                Csv(Common.EmployeeProfileCompletion.Calculate(employee).ToString()),
                Csv(employee.ArchivedAt.HasValue ? "Yes" : "No")));
        }

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(builder.ToString())).ToArray();
    }

    public async Task<OperationResult> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var employee = await unitOfWork.Organization.Query(false)
            .FirstOrDefaultAsync(item => item.Id == id && item.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Employee not found");

        employee.IsDeleted = true;
        employee.Status = EmployeeStatus.Terminated;
        employee.UpdatedAt = clock.UtcNow;

        if (employee.UserId is { } userId)
        {
            var user = await unitOfWork.Identity.FindAsync(userId, ct);
            if (user is not null)
            {
                user.IsActive = false;
                user.IsDeleted = true;
                user.UpdatedAt = clock.UtcNow;
            }
        }

        await AddHistoryAsync(tenantId, employee.Id, "Deleted", "Employee", null,
            "Employee record soft-deleted", null, null, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Employee removed");
    }

    // ------------------------------------------------------------ dashboard

    public async Task<EmployeeDashboardDto> GetDashboardAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var today = clock.Today;
        var monthStart = UtcTimestamp(new DateOnly(today.Year, today.Month, 1));

        var employees = await unitOfWork.Organization.Query()
            .Where(employee => employee.TenantId == tenantId && employee.ArchivedAt == null)
            .Include(employee => employee.Department)
            .Include(employee => employee.Designation)
            .ToListAsync(ct);

        var documents = await unitOfWork.Organization.Documents.Query()
            .Where(document => document.TenantId == tenantId)
            .Select(document => new DocumentState(document.EmployeeId, document.IsVerified, document.ExpiresAt))
            .ToListAsync(ct);

        var documentsByEmployee = documents
            .GroupBy(document => document.EmployeeId)
            .ToDictionary(group => group.Key, group => group.ToList());

        var historyEntries = await unitOfWork.Organization.History.Query()
            .Where(entry => entry.TenantId == tenantId)
            .OrderByDescending(entry => entry.OccurredAt)
            .Take(8)
            .ToListAsync(ct);

        var history = historyEntries.Select(entry => entry.ToDto()).ToList();

        var recentJoiners = employees
            .Where(employee => employee.Status is EmployeeStatus.Active or EmployeeStatus.Probation or EmployeeStatus.Onboarding)
            .OrderByDescending(employee => employee.DateOfJoining)
            .Take(6)
            .Select(employee => employee.ToSummaryDto())
            .ToList();

        var birthdays = employees
            .Where(employee => employee.DateOfBirth.HasValue)
            .Select(employee => new
            {
                Employee = employee,
                DaysUntil = DaysUntil(today, employee.DateOfBirth!.Value.Month, employee.DateOfBirth.Value.Day)
            })
            .Where(entry => entry.DaysUntil <= 30)
            .OrderBy(entry => entry.DaysUntil)
            .Take(6)
            .Select(entry => new UpcomingDateDto(
                entry.Employee.Id,
                entry.Employee.FullName,
                entry.Employee.PhotoUrl,
                entry.Employee.DateOfBirth!.Value,
                entry.DaysUntil,
                null))
            .ToList();

        var anniversaries = employees
            .Select(employee => new
            {
                Employee = employee,
                DaysUntil = DaysUntil(today, employee.DateOfJoining.Month, employee.DateOfJoining.Day),
                Years = today.Year - employee.DateOfJoining.Year
            })
            .Where(entry => entry.Years >= 1 && entry.DaysUntil <= 45)
            .OrderBy(entry => entry.DaysUntil)
            .Take(6)
            .Select(entry => new AnniversaryDto(
                entry.Employee.Id,
                entry.Employee.FullName,
                entry.Employee.PhotoUrl,
                entry.Employee.DateOfJoining,
                entry.Years,
                entry.DaysUntil))
            .ToList();

        var pendingDocuments = documents.Count(document =>
            !document.IsVerified ||
            (document.ExpiresAt.HasValue && document.ExpiresAt.Value <= clock.UtcNow.AddDays(30)));

        var attention = new List<EmployeeAttentionDto>();
        foreach (var employee in employees)
        {
            var reason = AttentionReason(employee, documentsByEmployee, today);
            if (reason is null)
                continue;

            attention.Add(new EmployeeAttentionDto(employee.Id, employee.FullName, reason.Value.Reason, reason.Value.Severity));
            if (attention.Count >= 12)
                break;
        }

        return new EmployeeDashboardDto(
            TotalEmployees: employees.Count,
            ActiveEmployees: employees.Count(employee => employee.Status == EmployeeStatus.Active),
            OnLeave: employees.Count(employee => employee.Status == EmployeeStatus.OnLeave),
            NewThisMonth: employees.Count(employee => employee.DateOfJoining >= monthStart),
            PendingOnboarding: employees.Count(employee =>
                employee.Status is EmployeeStatus.Invited or EmployeeStatus.Onboarding ||
                employee.OnboardingStatus != EmploymentOnboardingStatus.Approved),
            OnProbation: employees.Count(employee => employee.Status == EmployeeStatus.Probation),
            ServingNotice: employees.Count(employee => employee.Status == EmployeeStatus.NoticePeriod),
            Exited: employees.Count(employee =>
                employee.Status is EmployeeStatus.Exited or EmployeeStatus.Resigned or EmployeeStatus.Terminated),
            ByDepartment: GroupCount(employees, employee => employee.Department?.Name ?? "Unassigned"),
            ByEmploymentType: GroupCount(employees, employee => SplitWords(employee.EmploymentType.ToString())),
            RecentJoiners: recentJoiners,
            UpcomingBirthdays: birthdays,
            UpcomingAnniversaries: anniversaries,
            PendingDocuments: pendingDocuments,
            RecentActivities: history,
            NeedsAttention: attention);
    }

    private static (string Reason, string Severity)? AttentionReason(
        Employee employee,
        IReadOnlyDictionary<Guid, List<DocumentState>> documentsByEmployee,
        DateOnly today)
    {
        if (employee.ProbationEndsAt is { } probationEnds)
        {
            var days = Math.Abs((DateOnly.FromDateTime(probationEnds) .DayNumber - today.DayNumber));
            if (DateOnly.FromDateTime(probationEnds) >= today && days <= 30)
                return ($"Probation ends in {days} day{(days == 1 ? string.Empty : "s")}", "warning");
        }

        if (employee.Status is EmployeeStatus.Invited or EmployeeStatus.Onboarding ||
            employee.OnboardingStatus != EmploymentOnboardingStatus.Approved)
            return ("Onboarding checklist is incomplete", "info");

        if (employee.ManagerId is null)
            return ("No reporting manager assigned", "warning");

        if (!documentsByEmployee.TryGetValue(employee.Id, out var documents) || documents.Count == 0)
            return ("No employee documents on file", "info");

        var completion = Common.EmployeeProfileCompletion.Calculate(employee);
        if (completion < 60)
            return ($"Profile is only {completion}% complete", "info");

        return null;
    }

    // ------------------------------------------------------------ workspace tabs

    public async Task<EmployeeWorkspaceDto> GetWorkspaceAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var employee = await EmployeesWithLookups(tenantId).FirstOrDefaultAsync(item => item.Id == id, ct)
            ?? throw new NotFoundException("Employee not found");

        await EnsureCanViewSensitiveAsync(employee, ct);

        var today = clock.Today;
        var monthStart = new DateOnly(today.Year, today.Month, 1);

        var attendance = await unitOfWork.Attendance.Query()
            .Where(record => record.TenantId == tenantId && record.EmployeeId == id &&
                             record.Date >= monthStart && record.Date <= today)
            .ToListAsync(ct);

        var balances = await unitOfWork.Leaves.Balances.Query()
            .Where(balance => balance.TenantId == tenantId && balance.EmployeeId == id && balance.Year == today.Year)
            .ToListAsync(ct);

        var activeProjects = await unitOfWork.Projects.Members.Query()
            .Where(member => member.TenantId == tenantId && member.EmployeeId == id &&
                             member.Project != null && member.Project.Status == ProjectStatus.Active)
            .CountAsync(ct);

        var tasks = await unitOfWork.Projects.Tasks.Query()
            .Where(task => task.TenantId == tenantId && task.AssignedToEmployeeId == id &&
                           task.Status != TaskItemStatus.Done)
            .ToListAsync(ct);

        var documents = await unitOfWork.Organization.Documents.Query()
            .Where(document => document.TenantId == tenantId && document.EmployeeId == id)
            .ToListAsync(ct);

        var activeAssets = await unitOfWork.Assets.Assignments.Query()
            .CountAsync(assignment => assignment.TenantId == tenantId &&
                                      assignment.EmployeeId == id &&
                                      assignment.ReturnedAt == null, ct);

        var activity = await unitOfWork.Organization.History.Query()
            .Where(entry => entry.TenantId == tenantId && entry.EmployeeId == id)
            .OrderByDescending(entry => entry.OccurredAt)
            .Take(6)
            .Select(entry => entry.ToDto())
            .ToListAsync(ct);

        return new EmployeeWorkspaceDto(
            Employee: employee.ToDto(),
            PresentDays: attendance.Count(record => record.Status is AttendanceStatus.Present or AttendanceStatus.Remote),
            AbsentDays: attendance.Count(record => record.Status == AttendanceStatus.Absent),
            LateDays: attendance.Count(record => record.Status == AttendanceStatus.Late),
            TotalHours: Math.Round(attendance.Sum(record => record.TotalMinutes) / 60d, 2),
            AvailableLeaveDays: Math.Round(balances.Sum(balance => balance.AvailableDays), 2),
            ActiveProjects: activeProjects,
            OpenTasks: tasks.Count,
            OverdueTasks: tasks.Count(task => task.DueDate.HasValue && task.DueDate.Value < today),
            DocumentCount: documents.Count,
            PendingDocumentCount: documents.Count(document =>
                !document.IsVerified ||
                (document.ExpiresAt.HasValue && document.ExpiresAt.Value <= clock.UtcNow.AddDays(30))),
            ActiveAssets: activeAssets,
            RecentActivity: activity);
    }

    public async Task<EmployeeAttendanceTabDto> GetAttendanceAsync(
        Guid id, DateOnly? from, DateOnly? to, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeExistsAsync(tenantId, id, ct);
        await EnsureCanViewSensitiveAsync(id, ct);

        var rangeEnd = to ?? clock.Today;
        var rangeStart = from ?? new DateOnly(rangeEnd.Year, rangeEnd.Month, 1);
        if (rangeEnd < rangeStart)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["from"] = ["The start date must be before the end date"]
            });

        if (rangeEnd.DayNumber - rangeStart.DayNumber > 366)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["from"] = ["Select a range of one year or less"]
            });

        var records = await unitOfWork.Attendance.Query()
            .Where(record => record.TenantId == tenantId && record.EmployeeId == id &&
                             record.Date >= rangeStart && record.Date <= rangeEnd)
            .OrderByDescending(record => record.Date)
            .Take(400)
            .Select(record => new EmployeeAttendanceRecordDto(
                record.Id, record.Date, record.ClockIn, record.ClockOut,
                record.TotalMinutes, record.Status.ToString(), record.WorkMode.ToString()))
            .ToListAsync(ct);

        return new EmployeeAttendanceTabDto(
            PresentDays: records.Count(record => record.Status is "Present" or "Remote" or "HalfDay"),
            AbsentDays: records.Count(record => record.Status == "Absent"),
            LateDays: records.Count(record => record.Status == "Late"),
            LeaveDays: records.Count(record => record.Status == "OnLeave"),
            TotalHours: Math.Round(records.Sum(record => record.TotalMinutes) / 60d, 2),
            Records: records);
    }

    public async Task<EmployeeLeaveTabDto> GetLeavesAsync(Guid id, int? year, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeExistsAsync(tenantId, id, ct);
        await EnsureCanViewSensitiveAsync(id, ct);

        var targetYear = year is > 2000 and < 2200 ? year.Value : clock.Today.Year;

        var balanceEntities = await unitOfWork.Leaves.Balances.Query()
            .Where(balance => balance.TenantId == tenantId && balance.EmployeeId == id && balance.Year == targetYear)
            .Include(balance => balance.LeaveType)
            .OrderBy(balance => balance.LeaveType!.Name)
            .ToListAsync(ct);

        var balances = balanceEntities
            .Select(balance => new EmployeeLeaveBalanceDto(
                balance.Id,
                balance.LeaveType?.Name ?? "Leave",
                balance.Year,
                balance.EntitledDays,
                balance.UsedDays,
                Math.Round(balance.AvailableDays, 2)))
            .ToList();

        var requests = await unitOfWork.Leaves.Query()
            .Where(request => request.TenantId == tenantId && request.EmployeeId == id)
            .Include(request => request.LeaveType)
            .OrderByDescending(request => request.AppliedAt)
            .Take(100)
            .Select(request => new EmployeeLeaveRequestDto(
                request.Id,
                request.LeaveType!.Name,
                request.StartDate,
                request.EndDate,
                request.TotalDays,
                request.Status.ToString(),
                request.AppliedAt,
                request.Reason))
            .ToListAsync(ct);

        return new EmployeeLeaveTabDto(balances, requests);
    }

    public async Task<IReadOnlyList<EmployeeProjectDto>> GetProjectsAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeExistsAsync(tenantId, id, ct);
        await EnsureCanViewSensitiveAsync(id, ct);

        return await unitOfWork.Projects.Members.Query()
            .Where(member => member.TenantId == tenantId && member.EmployeeId == id && member.Project != null)
            .Include(member => member.Project)
            .OrderByDescending(member => member.Project!.StartDate)
            .Take(100)
            .Select(member => new EmployeeProjectDto(
                member.ProjectId,
                member.Project!.Name,
                member.Project.Code,
                member.Role,
                member.Project.Status.ToString(),
                member.StartDate,
                member.EndDate,
                member.AllocatedHours))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<EmployeeTaskDto>> GetTasksAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeExistsAsync(tenantId, id, ct);
        await EnsureCanViewSensitiveAsync(id, ct);

        var today = clock.Today;

        var tasks = await unitOfWork.Projects.Tasks.Query()
            .Where(task => task.TenantId == tenantId && task.AssignedToEmployeeId == id)
            .Include(task => task.Project)
            .OrderBy(task => task.Status == TaskItemStatus.Done)
            .ThenBy(task => task.DueDate)
            .Take(200)
            .Select(task => new
            {
                task.Id,
                task.Title,
                ProjectName = task.Project!.Name,
                task.Status,
                task.Priority,
                task.DueDate,
                task.EstimatedHours,
                task.ActualHours
            })
            .ToListAsync(ct);

        return tasks.Select(task => new EmployeeTaskDto(
            task.Id,
            task.Title,
            task.ProjectName,
            task.Status.ToString(),
            task.Priority.ToString(),
            task.DueDate,
            task.EstimatedHours,
            task.ActualHours,
            task.Status != TaskItemStatus.Done && task.DueDate.HasValue && task.DueDate.Value < today))
            .ToList();
    }

    public async Task<IReadOnlyList<EmployeeTimeLogDto>> GetTimeLogsAsync(
        Guid id, DateOnly? from, DateOnly? to, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeExistsAsync(tenantId, id, ct);
        await EnsureCanViewSensitiveAsync(id, ct);

        var rangeEnd = to ?? clock.Today;
        var rangeStart = from ?? rangeEnd.AddDays(-30);

        return await unitOfWork.Projects.TimeLogs.Query()
            .Where(log => log.TenantId == tenantId && log.EmployeeId == id &&
                          log.Date >= rangeStart && log.Date <= rangeEnd)
            .Include(log => log.Project)
            .Include(log => log.Task)
            .OrderByDescending(log => log.Date)
            .Take(200)
            .Select(log => new EmployeeTimeLogDto(
                log.Id,
                log.Date,
                log.Project!.Name,
                log.Task != null ? log.Task.Title : null,
                log.Hours,
                log.Billable,
                log.Description))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<EmployeeAssetDto>> GetAssetsAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeExistsAsync(tenantId, id, ct);
        await EnsureCanViewSensitiveAsync(id, ct);

        return await unitOfWork.Assets.Assignments.Query()
            .Where(assignment => assignment.TenantId == tenantId && assignment.EmployeeId == id &&
                                 assignment.Asset != null)
            .Include(assignment => assignment.Asset).ThenInclude(asset => asset!.Category)
            .OrderByDescending(assignment => assignment.AssignedAt)
            .Take(100)
            .Select(assignment => new EmployeeAssetDto(
                assignment.Id,
                assignment.AssetId,
                assignment.Asset!.AssetTag,
                assignment.Asset.Name,
                assignment.Asset.Category != null ? assignment.Asset.Category.Name : null,
                assignment.Asset.SerialNumber,
                assignment.AssignedAt,
                assignment.ReturnedAt,
                assignment.ConditionOnAssign,
                assignment.ConditionOnReturn))
            .ToListAsync(ct);
    }

    public async Task<EmployeeCompensationDto> GetCompensationAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var employee = await unitOfWork.Organization.Query()
            .FirstOrDefaultAsync(item => item.Id == id && item.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Employee not found");

        var currentEmployee = await GetCurrentEmployeeAsync(ct);
        var isSelf = currentEmployee?.Id == employee.Id;

        // Salary is visible to payroll administrators and to the employee themselves —
        // never to a manager or peer without the payroll permission.
        var canView = (isSelf || currentUser.HasPermission(PermissionCatalog.PayrollView)) &&
                      await CanViewSensitiveAsync(employee, currentEmployee, ct);

        if (!canView)
            return new EmployeeCompensationDto(false, null, null, null, [], []);

        var structures = await unitOfWork.Payroll.Query()
            .Where(structure => structure.TenantId == tenantId && structure.EmployeeId == id)
            .OrderByDescending(structure => structure.EffectiveFrom)
            .ToListAsync(ct);

        var active = structures.FirstOrDefault(structure => structure.IsActive) ?? structures.FirstOrDefault();

        var components = active is null
            ? new List<CompensationComponentDto>()
            :
            [
                new("Basic salary", active.Basic, "earning"),
                new("House rent allowance", active.Hra, "earning"),
                new("Conveyance", active.Conveyance, "earning"),
                new("Medical allowance", active.MedicalAllowance, "earning"),
                new("Special allowance", active.SpecialAllowance, "earning"),
                new("Provident fund", active.ProvidentFund, "deduction"),
                new("Professional tax", active.ProfessionalTax, "deduction"),
                new("Tax deducted at source", active.Tds, "deduction")
            ];

        var history = structures
            .Select(structure => new SalaryRevisionDto(
                structure.Id,
                structure.EffectiveFrom,
                structure.EffectiveTo,
                structure.Gross,
                structure.Net,
                structure.Basic,
                structure.Hra,
                structure.Conveyance,
                structure.MedicalAllowance,
                structure.SpecialAllowance,
                structure.ProvidentFund,
                structure.ProfessionalTax,
                structure.Tds,
                structure.Currency,
                structure.RevisionReason,
                structure.IsActive))
            .ToList();

        return new EmployeeCompensationDto(
            true,
            active?.Currency,
            active?.Gross,
            active?.Net,
            components,
            history);
    }

    // ------------------------------------------------------------ history / documents

    public async Task<IReadOnlyList<EmployeeHistoryDto>> GetHistoryAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeExistsAsync(tenantId, id, ct);
        await EnsureCanViewSensitiveAsync(id, ct);

        var entries = await unitOfWork.Organization.History.Query()
            .Where(entry => entry.TenantId == tenantId && entry.EmployeeId == id)
            .OrderByDescending(entry => entry.OccurredAt)
            .Take(200)
            .ToListAsync(ct);

        return entries.Select(entry => entry.ToDto()).ToList();
    }

    public async Task<IReadOnlyList<EmployeeDocumentDto>> GetDocumentsAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeExistsAsync(tenantId, id, ct);
        await EnsureCanViewSensitiveAsync(id, ct);

        var documents = await unitOfWork.Organization.Documents.Query()
            .Where(document => document.TenantId == tenantId && document.EmployeeId == id)
            .OrderByDescending(document => document.CreatedAt)
            .ToListAsync(ct);

        return documents.Select(document => document.ToDto()).ToList();
    }

    public async Task<EmployeeDocumentDto> AddDocumentAsync(
        Guid id, AddEmployeeDocumentRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeExistsAsync(tenantId, id, ct);
        await EnsureCanViewSensitiveAsync(id, ct);

        if (!string.IsNullOrWhiteSpace(request.FileUrl) &&
            !Uri.TryCreate(request.FileUrl.Trim(), UriKind.Absolute, out _) &&
            !request.FileUrl.Trim().StartsWith('/'))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["fileUrl"] = ["Provide an absolute document link"]
            });

        var document = new EmployeeDocument
        {
            TenantId = tenantId,
            EmployeeId = id,
            Type = request.Type,
            Title = request.Title.Trim(),
            FileName = request.FileName.Trim(),
            FileUrl = request.FileUrl.Trim(),
            IssuedAt = request.IssuedAt,
            ExpiresAt = request.ExpiresAt,
            Notes = Clean(request.Notes),
            UploadedBy = currentUser.Email ?? "system",
            UploadedByUserId = currentUser.UserId
        };

        await unitOfWork.Organization.Documents.AddAsync(document, ct);
        await AddHistoryAsync(tenantId, id, "DocumentUploaded", "Document", document.Id,
            $"Document '{document.Title}' uploaded", null, document.Type.ToString(), ct);
        await unitOfWork.SaveChangesAsync(ct);

        return document.ToDto();
    }

    /// <summary>
    /// Stores an uploaded file through <see cref="IFileStorage"/> after size, type and
    /// scan checks. The binary is served back only through the authorised download
    /// endpoint, never from a public URL.
    /// </summary>
    public async Task<EmployeeDocumentDto> UploadDocumentAsync(
        Guid id, UploadEmployeeDocumentCommand command, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeExistsAsync(tenantId, id, ct);
        await EnsureCanViewSensitiveAsync(id, ct);

        if (command.Content.LongLength == 0)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["file"] = ["Select a file to upload"]
            });

        if (command.Content.LongLength > EmployeeDocumentPolicy.MaxBytes)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["file"] = [$"Documents must be {EmployeeDocumentPolicy.MaxBytes / (1024 * 1024)} MB or smaller"]
            });

        var extension = EmployeeDocumentPolicy.NormalizeExtension(command.FileName)
            ?? throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["file"] = [$"Allowed file types: {string.Join(", ", EmployeeDocumentPolicy.AllowedExtensions)}"]
            });

        if (string.IsNullOrWhiteSpace(command.Title))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["title"] = ["A document title is required"]
            });

        await fileScanHook.EnsureSafeAsync(command.Content, command.FileName, ct);

        var contentType = string.IsNullOrWhiteSpace(command.ContentType)
            ? EmployeeDocumentPolicy.ContentTypeFor(extension)
            : command.ContentType!;

        var stored = await fileStorage.SaveAsync(
            tenantId, id, command.Content, command.FileName, contentType, ct);

        var document = new EmployeeDocument
        {
            TenantId = tenantId,
            EmployeeId = id,
            Type = command.Type,
            Title = command.Title.Trim(),
            FileName = Path.GetFileName(command.FileName),
            FileUrl = string.Empty,
            StorageKey = stored.StorageKey,
            ContentType = stored.ContentType,
            SizeBytes = stored.SizeBytes,
            ChecksumSha256 = stored.ChecksumSha256,
            IssuedAt = command.IssuedAt,
            ExpiresAt = command.ExpiresAt,
            Notes = Clean(command.Notes),
            UploadedBy = currentUser.Email ?? "system",
            UploadedByUserId = currentUser.UserId
        };

        document.FileUrl = $"/api/v1/employees/documents/{document.Id}/download";

        await unitOfWork.Organization.Documents.AddAsync(document, ct);
        await AddHistoryAsync(tenantId, id, "DocumentUploaded", "Document", document.Id,
            $"Document '{document.Title}' uploaded", null, document.Type.ToString(), ct);
        await unitOfWork.SaveChangesAsync(ct);

        return document.ToDto();
    }

    public async Task<EmployeeDocumentFileDto> GetDocumentFileAsync(
        Guid documentId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var document = await unitOfWork.Organization.Documents.Query()
            .FirstOrDefaultAsync(item => item.Id == documentId && item.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Document not found");

        await EnsureCanViewSensitiveAsync(document.EmployeeId, ct);

        if (string.IsNullOrWhiteSpace(document.StorageKey))
            throw new BusinessRuleException("This document is an external link, not a stored file");

        await using var stream = await fileStorage.OpenAsync(document.StorageKey, ct)
            ?? throw new NotFoundException("The stored file is no longer available");

        using var buffer = new MemoryStream();
        await stream.CopyToAsync(buffer, ct);

        return new EmployeeDocumentFileDto(
            buffer.ToArray(),
            document.ContentType ?? "application/octet-stream",
            document.FileName);
    }

    public async Task<EmployeeDocumentDto> VerifyDocumentAsync(
        Guid documentId, VerifyEmployeeDocumentRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var document = await unitOfWork.Organization.Documents.Query(false)
            .FirstOrDefaultAsync(item => item.Id == documentId && item.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Document not found");

        await EnsureCanViewSensitiveAsync(document.EmployeeId, ct);

        document.IsVerified = request.IsVerified;
        document.VerifiedAt = request.IsVerified ? clock.UtcNow : null;
        document.VerifiedBy = request.IsVerified ? currentUser.Email : null;
        document.UpdatedAt = clock.UtcNow;

        await AddHistoryAsync(tenantId, document.EmployeeId,
            request.IsVerified ? "DocumentVerified" : "DocumentVerificationRevoked",
            "Document", document.Id, $"Document '{document.Title}' verification updated", null, null, ct);

        await unitOfWork.SaveChangesAsync(ct);
        return document.ToDto();
    }

    public async Task<OperationResult> DeleteDocumentAsync(Guid documentId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var document = await unitOfWork.Organization.Documents.Query(false)
            .FirstOrDefaultAsync(item => item.Id == documentId && item.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Document not found");

        await EnsureCanViewSensitiveAsync(document.EmployeeId, ct);

        unitOfWork.Organization.Documents.Remove(document);

        if (!string.IsNullOrWhiteSpace(document.StorageKey))
            await fileStorage.DeleteAsync(document.StorageKey, ct);

        await AddHistoryAsync(tenantId, document.EmployeeId, "DocumentRemoved", "Document", document.Id,
            $"Document '{document.Title}' removed", null, null, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Document removed");
    }

    public async Task<EmergencyContactDto> UpsertEmergencyContactAsync(
        Guid id, UpsertEmergencyContactRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeExistsAsync(tenantId, id, ct);
        await EnsureCanViewSensitiveAsync(id, ct);

        var contact = await unitOfWork.Organization.EmergencyContacts.Query(false)
            .FirstOrDefaultAsync(item => item.EmployeeId == id && item.TenantId == tenantId, ct);

        if (contact is null)
        {
            contact = new EmergencyContact { TenantId = tenantId, EmployeeId = id };
            await unitOfWork.Organization.EmergencyContacts.AddAsync(contact, ct);
        }

        contact.Name = request.Name.Trim();
        contact.Relationship = request.Relationship.Trim();
        contact.PhoneNumber = request.PhoneNumber.Trim();
        contact.Email = Clean(request.Email);
        contact.UpdatedAt = clock.UtcNow;

        await AddHistoryAsync(tenantId, id, "EmergencyContactUpdated", "Personal", contact.Id,
            "Emergency contact updated", null, null, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return contact.ToDto();
    }

    // ------------------------------------------------------------ onboarding drafts

    public async Task<PagedResult<EmployeeDraftDto>> GetDraftsAsync(PageQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var drafts = await unitOfWork.Organization.Drafts.Query()
            .Where(draft => draft.TenantId == tenantId)
            .OrderByDescending(draft => draft.CreatedAt)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return drafts.Map(draft => draft.ToDto());
    }

    public async Task<EmployeeDraftDto> GetDraftAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var draft = await unitOfWork.Organization.Drafts.Query()
            .FirstOrDefaultAsync(item => item.Id == id && item.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Onboarding draft not found");

        return draft.ToDto();
    }

    public async Task<EmployeeDraftDto> CreateDraftAsync(CreateEmployeeDraftRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var draft = new EmployeeDraft
        {
            TenantId = tenantId,
            OwnerUserId = currentUser.RequireUserId(),
            CurrentStep = request.CurrentStep < 1 ? 1 : request.CurrentStep,
            DataJson = string.IsNullOrWhiteSpace(request.DataJson) ? "{}" : request.DataJson,
            Status = EmploymentOnboardingStatus.Draft
        };

        await unitOfWork.Organization.Drafts.AddAsync(draft, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return draft.ToDto();
    }

    public async Task<EmployeeDraftDto> UpdateDraftAsync(Guid id, UpdateEmployeeDraftRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var draft = await unitOfWork.Organization.Drafts.Query(false)
            .FirstOrDefaultAsync(item => item.Id == id && item.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Onboarding draft not found");

        if (draft.Status is EmploymentOnboardingStatus.Approved)
            throw new BusinessRuleException("Approved drafts cannot be edited");

        if (request.CurrentStep is { } step)
            draft.CurrentStep = step < 1 ? 1 : step;

        if (request.DataJson is not null)
        {
            EnsureValidJson(request.DataJson);
            draft.DataJson = request.DataJson;
        }

        draft.UpdatedAt = clock.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
        return draft.ToDto();
    }

    public async Task<EmployeeDraftDto> SubmitDraftAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var draft = await unitOfWork.Organization.Drafts.Query(false)
            .FirstOrDefaultAsync(item => item.Id == id && item.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Onboarding draft not found");

        EnsureValidJson(draft.DataJson);
        draft.Status = EmploymentOnboardingStatus.Submitted;
        draft.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return draft.ToDto();
    }

    public async Task<EmployeeDraftDto> ReviewDraftAsync(Guid id, ReviewEmployeeDraftRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var draft = await unitOfWork.Organization.Drafts.Query(false)
            .FirstOrDefaultAsync(item => item.Id == id && item.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Onboarding draft not found");

        if (draft.Status != EmploymentOnboardingStatus.Submitted)
            throw new BusinessRuleException("Only submitted drafts can be reviewed");

        if (request.Approve)
        {
            CreateEmployeeRequest payload;
            try
            {
                payload = JsonSerializer.Deserialize<CreateEmployeeRequest>(draft.DataJson, DraftJsonOptions)
                    ?? throw new AppValidationException(new Dictionary<string, string[]>
                    {
                        ["dataJson"] = ["Draft payload is empty"]
                    });
            }
            catch (JsonException)
            {
                throw new AppValidationException(new Dictionary<string, string[]>
                {
                    ["dataJson"] = ["Draft payload does not match the employee onboarding schema"]
                });
            }

            var employee = await CreateAsync(payload, ct);
            draft.SubmittedEmployeeId = employee.Id;
            draft.Status = EmploymentOnboardingStatus.Approved;
        }
        else
        {
            draft.Status = EmploymentOnboardingStatus.Rejected;
        }

        draft.ReviewNotes = request.ReviewNotes;
        draft.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return draft.ToDto();
    }

    public async Task<OperationResult> DeleteDraftAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var draft = await unitOfWork.Organization.Drafts.Query(false)
            .FirstOrDefaultAsync(item => item.Id == id && item.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Onboarding draft not found");

        unitOfWork.Organization.Drafts.Remove(draft);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Draft deleted");
    }

    // ------------------------------------------------------------ authorization

    /// <summary>
    /// Sensitive employee data (personal contact details, documents, work history) is
    /// visible to platform administrators, HR operators, the employee themselves, their
    /// direct manager and their department manager.
    /// </summary>
    private Task<bool> CanViewSensitiveAsync(
        Employee employee, Employee? currentEmployee, CancellationToken ct) =>
        access.CanViewSensitiveAsync(employee, currentEmployee, ct);

    private Task EnsureCanViewSensitiveAsync(Guid employeeId, CancellationToken ct) =>
        access.EnsureCanViewSensitiveAsync(employeeId, ct);

    private Task EnsureCanViewSensitiveAsync(Employee employee, CancellationToken ct) =>
        access.EnsureCanViewSensitiveAsync(employee, ct);

    private Task<Employee?> GetCurrentEmployeeAsync(CancellationToken ct) =>
        access.GetCurrentEmployeeAsync(ct);

    // ------------------------------------------------------------ helpers

    private IQueryable<Employee> EmployeesWithLookups(Guid tenantId) =>
        unitOfWork.Organization.Query()
            .Where(employee => employee.TenantId == tenantId)
            .Include(employee => employee.Department)
            .Include(employee => employee.Designation)
            .Include(employee => employee.Manager);

    private async Task<EmployeeDto> MapEmployeeAsync(Guid id, CancellationToken ct)
    {
        var employee = await EmployeesWithLookups(currentUser.RequireTenantId())
            .FirstAsync(item => item.Id == id, ct);

        return employee.ToDto();
    }

    private async Task EnsureEmployeeExistsAsync(Guid tenantId, Guid id, CancellationToken ct)
    {
        var exists = await unitOfWork.Organization.ExistsAsync(
            employee => employee.Id == id && employee.TenantId == tenantId, ct);

        if (!exists)
            throw new NotFoundException("Employee not found");
    }

    private async Task EnsureLookupsAsync(
        Guid tenantId,
        Guid departmentId,
        Guid designationId,
        Guid? managerId,
        Guid? employeeId,
        Guid? attendancePolicyId,
        Guid? leavePolicyId,
        CancellationToken ct)
    {
        var departmentExists = await unitOfWork.Organization.Departments.ExistsAsync(
            department => department.Id == departmentId && department.TenantId == tenantId, ct);
        if (!departmentExists)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["departmentId"] = ["Department was not found in this workspace"]
            });

        var designationExists = await unitOfWork.Organization.Designations.ExistsAsync(
            designation => designation.Id == designationId && designation.TenantId == tenantId, ct);
        if (!designationExists)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["designationId"] = ["Designation was not found in this workspace"]
            });

        if (attendancePolicyId is { } attendanceId)
        {
            var exists = await unitOfWork.Attendance.Policies.ExistsAsync(
                policy => policy.Id == attendanceId && policy.TenantId == tenantId, ct);
            if (!exists)
                throw new AppValidationException(new Dictionary<string, string[]>
                {
                    ["attendancePolicyId"] = ["Attendance policy was not found"]
                });
        }

        if (leavePolicyId is { } leaveId)
        {
            var exists = await unitOfWork.Leaves.Policies.ExistsAsync(
                policy => policy.Id == leaveId && policy.TenantId == tenantId, ct);
            if (!exists)
                throw new AppValidationException(new Dictionary<string, string[]>
                {
                    ["leavePolicyId"] = ["Leave policy was not found"]
                });
        }

        if (managerId is not { } newManagerId)
            return;

        if (employeeId is { } currentId && currentId == newManagerId)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["managerId"] = ["An employee cannot report to themselves"]
            });

        var managerExists = await unitOfWork.Organization.ExistsAsync(
            manager => manager.Id == newManagerId && manager.TenantId == tenantId, ct);
        if (!managerExists)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["managerId"] = ["Reporting manager was not found in this workspace"]
            });

        if (employeeId is not { } subjectId)
            return;

        var cursor = newManagerId;
        for (var guard = 0; guard < 50; guard++)
        {
            var next = await unitOfWork.Organization.Query()
                .Where(manager => manager.Id == cursor && manager.TenantId == tenantId)
                .Select(manager => manager.ManagerId)
                .FirstOrDefaultAsync(ct);

            if (next is null)
                return;

            if (next == subjectId)
                throw new AppValidationException(new Dictionary<string, string[]>
                {
                    ["managerId"] = ["This reporting line would create a cycle"]
                });

            cursor = next.Value;
        }
    }

    private async Task ApplyAccessForStatusAsync(Employee employee, EmployeeStatus status, CancellationToken ct)
    {
        if (employee.UserId is not { } userId)
            return;

        var user = await unitOfWork.Identity.FindAsync(userId, ct);
        if (user is null)
            return;

        var disabled = status is EmployeeStatus.Exited or EmployeeStatus.Terminated or
            EmployeeStatus.Resigned or EmployeeStatus.Suspended;

        user.IsActive = !disabled;
        user.UpdatedAt = clock.UtcNow;
    }

    private async Task AddHistoryAsync(
        Guid tenantId,
        Guid employeeId,
        string action,
        string entity,
        Guid? entityId,
        string details,
        string? previousValue,
        string? newValue,
        CancellationToken ct)
    {
        await unitOfWork.Organization.History.AddAsync(new EmployeeHistory
        {
            TenantId = tenantId,
            EmployeeId = employeeId,
            Action = action,
            Entity = entity,
            EntityId = entityId,
            Details = details,
            PreviousValue = previousValue,
            NewValue = newValue,
            PerformedBy = currentUser.Email ?? "system",
            PerformedByUserId = currentUser.UserId,
            OccurredAt = clock.UtcNow
        }, ct);
    }

    private async Task<string?> DescribeAsync<T>(IQueryable<T> query, Guid id, CancellationToken ct)
        where T : Domain.Common.BaseEntity
    {
        var entity = await query.FirstOrDefaultAsync(item => item.Id == id, ct);
        return entity switch
        {
            Department department => department.Name,
            Designation designation => designation.Title,
            _ => null
        };
    }

    private async Task<string?> DescribeEmployeeAsync(Guid tenantId, Guid id, CancellationToken ct) =>
        await unitOfWork.Organization.Query()
            .Where(employee => employee.Id == id && employee.TenantId == tenantId)
            .Select(employee => employee.FirstName + " " + employee.LastName)
            .FirstOrDefaultAsync(ct);

    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string Csv(string? value)
    {
        var text = value ?? string.Empty;
        return text.Contains(',') || text.Contains('"') || text.Contains('\n')
            ? $"\"{text.Replace("\"", "\"\"")}\""
            : text;
    }

    private static IReadOnlyList<GroupCountDto> GroupCount<T>(IEnumerable<T> source, Func<T, string> selector) =>
        source
            .GroupBy(selector)
            .Select(group => new GroupCountDto(group.Key, group.Count()))
            .OrderByDescending(group => group.Count)
            .ThenBy(group => group.Label)
            .ToList();

    private static string SplitWords(string value) =>
        System.Text.RegularExpressions.Regex.Replace(value, "([a-z])([A-Z])", "$1 $2");

    private static DateTime UtcTimestamp(DateOnly date) =>
        DateTime.SpecifyKind(date.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);

    private static int DaysUntil(DateOnly today, int month, int day)
    {
        var next = SafeDate(today.Year, month, day);
        if (next < today)
            next = SafeDate(today.Year + 1, month, day);

        return next.DayNumber - today.DayNumber;
    }

    private static DateOnly SafeDate(int year, int month, int day) =>
        new(year, month, Math.Min(day, DateTime.DaysInMonth(year, month)));

    private static void EnsureValidJson(string json)
    {
        try
        {
            using var _ = JsonDocument.Parse(json);
        }
        catch (JsonException)
        {
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["dataJson"] = ["Draft payload must be valid JSON"]
            });
        }
    }

    private sealed record FieldChange(string Entity, string Field, string? Previous, string? Next);

    private sealed record DocumentState(Guid EmployeeId, bool IsVerified, DateTime? ExpiresAt);
}
