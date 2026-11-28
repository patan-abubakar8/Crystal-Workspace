using System.Text.Json;
using System.Text.Json.Serialization;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces;
using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Application.Interfaces.Services;
using CrystalSpace.Application.Mappings;
using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Application.Services;

public sealed class EmployeeService(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock,
    IPasswordHasher passwordHasher) : IEmployeeService
{
    private static readonly JsonSerializerOptions DraftJsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public async Task<PagedResult<EmployeeDto>> GetPagedAsync(EmployeeQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var employees = unitOfWork.Organization.Query()
            .Where(e => e.TenantId == tenantId)
            .Include(e => e.Department)
            .Include(e => e.Designation)
            .Include(e => e.Manager)
            .AsQueryable();

        if (query.DepartmentId is { } departmentId)
            employees = employees.Where(e => e.DepartmentId == departmentId);

        if (query.DesignationId is { } designationId)
            employees = employees.Where(e => e.DesignationId == designationId);

        if (query.Status is { } status)
            employees = employees.Where(e => e.Status == status);

        if (query.ManagerId is { } managerId)
            employees = employees.Where(e => e.ManagerId == managerId);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            employees = employees.Where(e =>
                e.FirstName.ToLower().Contains(term) ||
                e.LastName.ToLower().Contains(term) ||
                e.Email.ToLower().Contains(term) ||
                e.EmployeeCode.ToLower().Contains(term));
        }

        var paged = await employees
            .OrderBy(e => e.FirstName).ThenBy(e => e.LastName)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return paged.Map(e => e.ToDto());
    }

    public async Task<EmployeeDetailsDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var employee = await unitOfWork.Organization.Query()
            .Include(e => e.Department)
            .Include(e => e.Designation)
            .Include(e => e.Manager)
            .FirstOrDefaultAsync(e => e.Id == id && e.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Employee not found");

        var documents = await unitOfWork.Organization.Documents.Query()
            .Where(d => d.EmployeeId == id)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(ct);

        var contact = await unitOfWork.Organization.EmergencyContacts.Query()
            .FirstOrDefaultAsync(c => c.EmployeeId == id, ct);

        return new EmployeeDetailsDto(
            employee.ToDto(),
            contact?.ToDto(),
            documents.Select(d => d.ToDto()).ToList());
    }

    public async Task<EmployeeDto> CreateAsync(CreateEmployeeRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var code = request.EmployeeCode.Trim();

        await EnsureLookupsAsync(tenantId, request.DepartmentId, request.DesignationId, ct);

        if (await unitOfWork.Organization.EmployeeCodeExistsAsync(tenantId, code, ct))
            throw new ConflictException($"Employee code '{code}' is already in use");

        var email = request.Email.Trim().ToLowerInvariant();
        if (await unitOfWork.Organization.GetByEmailAsync(tenantId, email, ct) is not null)
            throw new ConflictException("An employee with this email already exists");

        Guid? userId = null;
        if (request.CreateLogin)
        {
            if (await unitOfWork.Identity.GetByEmailAsync(email, ct) is not null)
                throw new ConflictException("A login already exists for this email");

            var role = await unitOfWork.Identity.GetRoleByNameAsync(tenantId, "Employee", ct)
                ?? throw new BusinessRuleException("Default 'Employee' role is missing");

            var user = new User
            {
                TenantId = tenantId,
                Email = email,
                PasswordHash = passwordHasher.Hash(request.TemporaryPassword ?? "Welcome@123"),
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                PhoneNumber = request.PhoneNumber,
                RoleId = role.Id,
                IsActive = true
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
            MiddleName = request.MiddleName,
            LastName = request.LastName.Trim(),
            Email = email,
            PersonalEmail = request.PersonalEmail,
            PhoneNumber = request.PhoneNumber.Trim(),
            AlternatePhone = request.AlternatePhone,
            DateOfBirth = request.DateOfBirth,
            Gender = request.Gender,
            MaritalStatus = request.MaritalStatus,
            DateOfJoining = request.DateOfJoining,
            EmploymentType = request.EmploymentType,
            Status = EmployeeStatus.Active,
            DepartmentId = request.DepartmentId,
            DesignationId = request.DesignationId,
            ManagerId = request.ManagerId,
            WorkLocation = request.WorkLocation,
            OfficeLocation = request.OfficeLocation,
            Address = request.Address,
            City = request.City,
            Country = request.Country,
            BankName = request.BankName,
            BankAccountNumber = request.BankAccountNumber,
            TaxId = request.TaxId,
            OnboardingStatus = EmploymentOnboardingStatus.Approved
        };

        await unitOfWork.Organization.AddAsync(employee, ct);
        await AddHistoryAsync(tenantId, employee.Id, "Created", $"Employee {code} created", ct);
        await unitOfWork.SaveChangesAsync(ct);

        return await MapEmployeeAsync(employee.Id, ct);
    }

    public async Task<EmployeeDto> UpdateAsync(Guid id, UpdateEmployeeRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var employee = await FindTrackedAsync(tenantId, id, ct);

        await EnsureLookupsAsync(tenantId, request.DepartmentId, request.DesignationId, ct);

        var email = request.Email.Trim().ToLowerInvariant();
        var duplicate = await unitOfWork.Organization.GetByEmailAsync(tenantId, email, ct);
        if (duplicate is not null && duplicate.Id != id)
            throw new ConflictException("An employee with this email already exists");

        employee.FirstName = request.FirstName.Trim();
        employee.MiddleName = request.MiddleName;
        employee.LastName = request.LastName.Trim();
        employee.Email = email;
        employee.PersonalEmail = request.PersonalEmail;
        employee.PhoneNumber = request.PhoneNumber.Trim();
        employee.AlternatePhone = request.AlternatePhone;
        employee.DateOfBirth = request.DateOfBirth;
        employee.Gender = request.Gender;
        employee.MaritalStatus = request.MaritalStatus;
        employee.DateOfJoining = request.DateOfJoining;
        employee.EmploymentType = request.EmploymentType;
        employee.Status = request.Status;
        employee.DepartmentId = request.DepartmentId;
        employee.DesignationId = request.DesignationId;
        employee.ManagerId = request.ManagerId;
        employee.WorkLocation = request.WorkLocation;
        employee.OfficeLocation = request.OfficeLocation;
        employee.Address = request.Address;
        employee.City = request.City;
        employee.Country = request.Country;
        employee.BankName = request.BankName;
        employee.BankAccountNumber = request.BankAccountNumber;
        employee.TaxId = request.TaxId;
        employee.UpdatedAt = clock.UtcNow;

        await AddHistoryAsync(tenantId, employee.Id, "Updated", "Employee profile updated", ct);
        await unitOfWork.SaveChangesAsync(ct);

        return await MapEmployeeAsync(employee.Id, ct);
    }

    public async Task<EmployeeDto> ChangeStatusAsync(Guid id, ChangeEmployeeStatusRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var employee = await FindTrackedAsync(tenantId, id, ct);

        employee.Status = request.Status;
        employee.ExitDate = request.ExitDate;
        employee.UpdatedAt = clock.UtcNow;

        if (request.Status is EmployeeStatus.Resigned or EmployeeStatus.Terminated && employee.UserId is { } userId)
        {
            var user = await unitOfWork.Identity.FindAsync(userId, ct);
            if (user is not null)
            {
                user.IsActive = false;
                user.UpdatedAt = clock.UtcNow;
            }
        }

        await AddHistoryAsync(tenantId, employee.Id, "StatusChanged", $"Status set to {request.Status}", ct);
        await unitOfWork.SaveChangesAsync(ct);

        return await MapEmployeeAsync(employee.Id, ct);
    }

    public async Task<OperationResult> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var employee = await FindTrackedAsync(tenantId, id, ct);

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

        await AddHistoryAsync(tenantId, employee.Id, "Deleted", "Employee removed", ct);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Employee removed");
    }

    public async Task<IReadOnlyList<EmployeeHistoryDto>> GetHistoryAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeExistsAsync(tenantId, id, ct);

        var history = await unitOfWork.Organization.History.Query()
            .Where(h => h.EmployeeId == id)
            .OrderByDescending(h => h.OccurredAt)
            .ToListAsync(ct);

        return history.Select(h => h.ToDto()).ToList();
    }

    // ------------------------------------------------------------ documents

    public async Task<IReadOnlyList<EmployeeDocumentDto>> GetDocumentsAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeExistsAsync(tenantId, id, ct);

        var documents = await unitOfWork.Organization.Documents.Query()
            .Where(d => d.EmployeeId == id)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(ct);

        return documents.Select(d => d.ToDto()).ToList();
    }

    public async Task<EmployeeDocumentDto> AddDocumentAsync(Guid id, AddEmployeeDocumentRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeExistsAsync(tenantId, id, ct);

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
            Notes = request.Notes
        };

        await unitOfWork.Organization.Documents.AddAsync(document, ct);
        await AddHistoryAsync(tenantId, id, "DocumentAdded", $"Document '{document.Title}' added", ct);
        await unitOfWork.SaveChangesAsync(ct);

        return document.ToDto();
    }

    public async Task<OperationResult> DeleteDocumentAsync(Guid documentId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var document = await unitOfWork.Organization.Documents.Query(false)
            .FirstOrDefaultAsync(d => d.Id == documentId && d.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Document not found");

        unitOfWork.Organization.Documents.Remove(document);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Document removed");
    }

    public async Task<EmergencyContactDto> UpsertEmergencyContactAsync(Guid id, UpsertEmergencyContactRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        await EnsureEmployeeExistsAsync(tenantId, id, ct);

        var contact = await unitOfWork.Organization.EmergencyContacts.Query(false)
            .FirstOrDefaultAsync(c => c.EmployeeId == id, ct);

        if (contact is null)
        {
            contact = new EmergencyContact { TenantId = tenantId, EmployeeId = id };
            await unitOfWork.Organization.EmergencyContacts.AddAsync(contact, ct);
        }

        contact.Name = request.Name.Trim();
        contact.Relationship = request.Relationship.Trim();
        contact.PhoneNumber = request.PhoneNumber.Trim();
        contact.Email = request.Email;
        contact.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return contact.ToDto();
    }

    // ------------------------------------------------------------ onboarding drafts

    public async Task<PagedResult<EmployeeDraftDto>> GetDraftsAsync(PageQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var drafts = await unitOfWork.Organization.Drafts.Query()
            .Where(d => d.TenantId == tenantId)
            .OrderByDescending(d => d.CreatedAt)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return drafts.Map(d => d.ToDto());
    }

    public async Task<EmployeeDraftDto> GetDraftAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var draft = await unitOfWork.Organization.Drafts.Query()
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId, ct)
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
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId, ct)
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
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId, ct)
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
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId, ct)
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
            .FirstOrDefaultAsync(d => d.Id == id && d.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Onboarding draft not found");

        unitOfWork.Organization.Drafts.Remove(draft);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Draft deleted");
    }

    // ------------------------------------------------------------ helpers

    private async Task<Employee> FindTrackedAsync(Guid tenantId, Guid id, CancellationToken ct) =>
        await unitOfWork.Organization.Query(false)
            .FirstOrDefaultAsync(e => e.Id == id && e.TenantId == tenantId, ct)
        ?? throw new NotFoundException("Employee not found");

    private async Task EnsureEmployeeExistsAsync(Guid tenantId, Guid id, CancellationToken ct)
    {
        var exists = await unitOfWork.Organization.ExistsAsync(e => e.Id == id && e.TenantId == tenantId, ct);
        if (!exists)
            throw new NotFoundException("Employee not found");
    }

    private async Task EnsureLookupsAsync(Guid tenantId, Guid departmentId, Guid designationId, CancellationToken ct)
    {
        var departmentExists = await unitOfWork.Organization.Departments.ExistsAsync(d => d.Id == departmentId && d.TenantId == tenantId, ct);
        if (!departmentExists)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["departmentId"] = ["Department was not found in this workspace"]
            });

        var designationExists = await unitOfWork.Organization.Designations.ExistsAsync(d => d.Id == designationId && d.TenantId == tenantId, ct);
        if (!designationExists)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["designationId"] = ["Designation was not found in this workspace"]
            });
    }

    private async Task<EmployeeDto> MapEmployeeAsync(Guid id, CancellationToken ct)
    {
        var employee = await unitOfWork.Organization.Query()
            .Include(e => e.Department)
            .Include(e => e.Designation)
            .Include(e => e.Manager)
            .FirstAsync(e => e.Id == id, ct);

        return employee.ToDto();
    }

    private async Task AddHistoryAsync(Guid tenantId, Guid employeeId, string action, string details, CancellationToken ct)
    {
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
}
