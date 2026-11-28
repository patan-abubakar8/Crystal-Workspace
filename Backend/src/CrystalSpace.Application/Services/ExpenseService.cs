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

public sealed class ExpenseService(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock) : IExpenseService
{
    // ------------------------------------------------------------ categories

    public async Task<IReadOnlyList<ExpenseCategoryDto>> GetCategoriesAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var categories = await unitOfWork.Expenses.Categories.Query()
            .Where(c => c.TenantId == tenantId)
            .OrderBy(c => c.Name)
            .ToListAsync(ct);

        var counts = await unitOfWork.Expenses.Query()
            .Where(e => e.TenantId == tenantId)
            .GroupBy(e => e.CategoryId)
            .Select(g => new { CategoryId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.CategoryId, x => x.Count, ct);

        return categories.Select(c => c.ToDto(counts.GetValueOrDefault(c.Id))).ToList();
    }

    public async Task<ExpenseCategoryDto> GetCategoryAsync(Guid id, CancellationToken ct = default)
    {
        var category = await FindCategoryAsync(id, ct);
        var count = await unitOfWork.Expenses.CountAsync(
            e => e.TenantId == category.TenantId && e.CategoryId == id, ct);

        return category.ToDto(count);
    }

    public async Task<ExpenseCategoryDto> CreateCategoryAsync(CreateExpenseCategoryRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var code = request.Code.Trim().ToUpperInvariant();

        if (await unitOfWork.Expenses.Categories.ExistsAsync(
                c => c.TenantId == tenantId && c.Code.ToUpper() == code, ct))
            throw new ConflictException($"An expense category with code '{code}' already exists");

        var category = new ExpenseCategory
        {
            TenantId = tenantId,
            Name = request.Name.Trim(),
            Code = code,
            RequiresReceipt = request.RequiresReceipt,
            MaxAmountPerClaim = request.MaxAmountPerClaim,
            IsActive = true
        };

        await unitOfWork.Expenses.Categories.AddAsync(category, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return category.ToDto(0);
    }

    public async Task<ExpenseCategoryDto> UpdateCategoryAsync(Guid id, UpdateExpenseCategoryRequest request, CancellationToken ct = default)
    {
        var category = await FindCategoryAsync(id, ct, tracked: true);
        var code = request.Code.Trim().ToUpperInvariant();

        if (await unitOfWork.Expenses.Categories.ExistsAsync(
                c => c.TenantId == category.TenantId && c.Code.ToUpper() == code && c.Id != id, ct))
            throw new ConflictException($"An expense category with code '{code}' already exists");

        category.Name = request.Name.Trim();
        category.Code = code;
        category.RequiresReceipt = request.RequiresReceipt;
        category.MaxAmountPerClaim = request.MaxAmountPerClaim;
        category.IsActive = request.IsActive;
        category.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await GetCategoryAsync(id, ct);
    }

    public async Task<OperationResult> DeleteCategoryAsync(Guid id, CancellationToken ct = default)
    {
        var category = await FindCategoryAsync(id, ct, tracked: true);

        if (await unitOfWork.Expenses.ExistsAsync(e => e.TenantId == category.TenantId && e.CategoryId == id, ct))
            throw new BusinessRuleException("Expenses reference this category; deactivate it instead");

        unitOfWork.Expenses.Categories.Remove(category);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Expense category deleted");
    }

    // ------------------------------------------------------------ expenses

    public async Task<PagedResult<ExpenseDto>> GetPagedAsync(ExpenseQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var expenses = unitOfWork.Expenses.Query()
            .Where(e => e.TenantId == tenantId)
            .Include(e => e.Employee)
            .Include(e => e.Category)
            .AsQueryable();

        if (query.EmployeeId is { } employeeId)
            expenses = expenses.Where(e => e.EmployeeId == employeeId);

        if (query.CategoryId is { } categoryId)
            expenses = expenses.Where(e => e.CategoryId == categoryId);

        if (query.Status is { } status)
            expenses = expenses.Where(e => e.Status == status);

        if (query.FromDate is { } from)
            expenses = expenses.Where(e => e.ExpenseDate >= from);

        if (query.ToDate is { } to)
            expenses = expenses.Where(e => e.ExpenseDate <= to);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            expenses = expenses.Where(e =>
                e.Title.ToLower().Contains(term) ||
                e.Employee!.FirstName.ToLower().Contains(term) ||
                e.Employee!.LastName.ToLower().Contains(term));
        }

        var paged = await expenses
            .OrderByDescending(e => e.ExpenseDate)
            .ThenByDescending(e => e.CreatedAt)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return paged.Map(e => e.ToDto());
    }

    public async Task<ExpenseDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        return await MapAsync(tenantId, id, ct);
    }

    public async Task<ExpenseDto> CreateAsync(CreateExpenseRequest request, Guid? employeeId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var resolvedEmployeeId = await unitOfWork.ResolveEmployeeAsync(currentUser, employeeId, ct);
        var category = await FindCategoryAsync(request.CategoryId, ct);

        ValidateClaim(category, request.Amount, request.ReceiptUrl);

        if (request.Amount <= 0)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["amount"] = ["Amount must be greater than zero"]
            });

        var expense = new Expense
        {
            TenantId = tenantId,
            EmployeeId = resolvedEmployeeId,
            CategoryId = category.Id,
            Title = request.Title.Trim(),
            Description = request.Description,
            Amount = request.Amount,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "USD" : request.Currency.Trim().ToUpperInvariant(),
            ExpenseDate = request.ExpenseDate,
            ReceiptUrl = request.ReceiptUrl,
            Status = request.Submit ? ExpenseStatus.Submitted : ExpenseStatus.Draft,
            SubmittedAt = request.Submit ? clock.UtcNow : null
        };

        await unitOfWork.Expenses.AddAsync(expense, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return await MapAsync(tenantId, expense.Id, ct);
    }

    public async Task<ExpenseDto> UpdateAsync(Guid id, UpdateExpenseRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var expense = await FindTrackedAsync(tenantId, id, ct);

        if (expense.Status is ExpenseStatus.Approved or ExpenseStatus.Reimbursed)
            throw new BusinessRuleException("Approved or reimbursed expenses cannot be edited");

        var category = await FindCategoryAsync(request.CategoryId, ct);
        ValidateClaim(category, request.Amount, request.ReceiptUrl);

        expense.CategoryId = category.Id;
        expense.Title = request.Title.Trim();
        expense.Description = request.Description;
        expense.Amount = request.Amount;
        expense.ExpenseDate = request.ExpenseDate;
        expense.ReceiptUrl = request.ReceiptUrl;
        expense.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await MapAsync(tenantId, id, ct);
    }

    public async Task<ExpenseDto> SubmitAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var expense = await FindTrackedAsync(tenantId, id, ct);

        if (expense.Status != ExpenseStatus.Draft)
            throw new BusinessRuleException("Only draft expenses can be submitted");

        var category = await FindCategoryAsync(expense.CategoryId, ct);
        ValidateClaim(category, expense.Amount, expense.ReceiptUrl);

        expense.Status = ExpenseStatus.Submitted;
        expense.SubmittedAt = clock.UtcNow;
        expense.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await MapAsync(tenantId, id, ct);
    }

    public async Task<OperationResult> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var expense = await FindTrackedAsync(tenantId, id, ct);

        if (expense.Status is ExpenseStatus.Approved or ExpenseStatus.Reimbursed)
            throw new BusinessRuleException("Approved or reimbursed expenses cannot be deleted");

        unitOfWork.Expenses.Remove(expense);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Expense deleted");
    }

    public async Task<ExpenseDto> ReviewAsync(Guid id, ReviewExpenseRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var expense = await FindTrackedAsync(tenantId, id, ct);

        if (expense.Status != ExpenseStatus.Submitted)
            throw new BusinessRuleException("Only submitted expenses can be reviewed");

        var decision = (request.Decision ?? string.Empty).Trim().ToLowerInvariant();
        if (decision is not ("approve" or "approved" or "reject" or "rejected"))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["decision"] = ["Decision must be 'approve' or 'reject'"]
            });

        expense.Status = decision.StartsWith("approve") ? ExpenseStatus.Approved : ExpenseStatus.Rejected;
        expense.ReviewComment = request.Comment;
        expense.ReviewedAt = clock.UtcNow;
        expense.ReviewedByUserId = currentUser.UserId;
        expense.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await MapAsync(tenantId, id, ct);
    }

    public async Task<ExpenseDto> ReimburseAsync(Guid id, ReimburseExpenseRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var expense = await FindTrackedAsync(tenantId, id, ct);

        if (expense.Status != ExpenseStatus.Approved)
            throw new BusinessRuleException("Only approved expenses can be reimbursed");

        expense.Status = ExpenseStatus.Reimbursed;
        expense.ReimbursedAt = clock.UtcNow;
        expense.PaymentReference = request.PaymentReference;
        expense.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await MapAsync(tenantId, id, ct);
    }

    public async Task<ExpenseSummaryDto> GetSummaryAsync(
        DateOnly from, DateOnly to, Guid? employeeId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var query = unitOfWork.Expenses.Query()
            .Where(e => e.TenantId == tenantId && e.ExpenseDate >= from && e.ExpenseDate <= to)
            .Include(e => e.Category)
            .AsQueryable();

        if (employeeId is { } employeeFilter)
            query = query.Where(e => e.EmployeeId == employeeFilter);

        var expenses = await query.ToListAsync(ct);

        var submitted = expenses
            .Where(e => e.Status is not ExpenseStatus.Draft)
            .Sum(e => e.Amount);

        var approved = expenses
            .Where(e => e.Status is ExpenseStatus.Approved or ExpenseStatus.Reimbursed)
            .Sum(e => e.Amount);

        var reimbursed = expenses
            .Where(e => e.Status == ExpenseStatus.Reimbursed)
            .Sum(e => e.Amount);

        var breakdown = expenses
            .GroupBy(e => e.Category?.Name ?? "Uncategorised")
            .Select(g => new ExpenseBreakdownDto(g.Key, g.Sum(e => e.Amount), g.Count()))
            .OrderByDescending(g => g.Amount)
            .ToList();

        return new ExpenseSummaryDto(from, to, submitted, approved, reimbursed, expenses.Count, breakdown);
    }

    // ------------------------------------------------------------ helpers

    private static void ValidateClaim(ExpenseCategory category, decimal amount, string? receiptUrl)
    {
        if (!category.IsActive)
            throw new BusinessRuleException("This expense category is inactive");

        if (category.MaxAmountPerClaim is { } max && amount > max)
            throw new BusinessRuleException(
                $"{category.Name} claims are capped at {max:0.##} per submission");

        if (category.RequiresReceipt && string.IsNullOrWhiteSpace(receiptUrl))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["receiptUrl"] = [$"{category.Name} claims require a receipt"]
            });
    }

    private async Task<Expense> FindTrackedAsync(Guid tenantId, Guid id, CancellationToken ct) =>
        await unitOfWork.Expenses.Query(false)
            .FirstOrDefaultAsync(e => e.Id == id && e.TenantId == tenantId, ct)
        ?? throw new NotFoundException("Expense not found");

    private async Task<ExpenseDto> MapAsync(Guid tenantId, Guid id, CancellationToken ct)
    {
        var expense = await unitOfWork.Expenses.Query()
            .Where(e => e.Id == id && e.TenantId == tenantId)
            .Include(e => e.Employee)
            .Include(e => e.Category)
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Expense not found");

        return expense.ToDto();
    }

    private async Task<ExpenseCategory> FindCategoryAsync(Guid id, CancellationToken ct, bool tracked = false)
    {
        var tenantId = currentUser.RequireTenantId();
        var query = tracked ? unitOfWork.Expenses.Categories.Query(false) : unitOfWork.Expenses.Categories.Query();

        return await query.FirstOrDefaultAsync(c => c.Id == id && c.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Expense category not found");
    }
}
