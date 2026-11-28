using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Domain.Common;

namespace CrystalSpace.Application.Interfaces.Services;

public interface IExpenseService
{
    Task<IReadOnlyList<ExpenseCategoryDto>> GetCategoriesAsync(CancellationToken ct = default);
    Task<ExpenseCategoryDto> GetCategoryAsync(Guid id, CancellationToken ct = default);
    Task<ExpenseCategoryDto> CreateCategoryAsync(CreateExpenseCategoryRequest request, CancellationToken ct = default);
    Task<ExpenseCategoryDto> UpdateCategoryAsync(Guid id, UpdateExpenseCategoryRequest request, CancellationToken ct = default);
    Task<OperationResult> DeleteCategoryAsync(Guid id, CancellationToken ct = default);

    Task<PagedResult<ExpenseDto>> GetPagedAsync(ExpenseQuery query, CancellationToken ct = default);
    Task<ExpenseDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<ExpenseDto> CreateAsync(CreateExpenseRequest request, Guid? employeeId, CancellationToken ct = default);
    Task<ExpenseDto> UpdateAsync(Guid id, UpdateExpenseRequest request, CancellationToken ct = default);
    Task<ExpenseDto> SubmitAsync(Guid id, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(Guid id, CancellationToken ct = default);
    Task<ExpenseDto> ReviewAsync(Guid id, ReviewExpenseRequest request, CancellationToken ct = default);
    Task<ExpenseDto> ReimburseAsync(Guid id, ReimburseExpenseRequest request, CancellationToken ct = default);
    Task<ExpenseSummaryDto> GetSummaryAsync(DateOnly from, DateOnly to, Guid? employeeId, CancellationToken ct = default);
}
