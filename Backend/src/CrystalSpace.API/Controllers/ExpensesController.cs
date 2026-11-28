using CrystalSpace.Api.Filters;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrystalSpace.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/expenses")]
public sealed class ExpensesController(IUnitOfService services) : ControllerBase
{
    // ------------------------------------------------------------ categories

    [HttpGet("categories")]
    [RequirePermission(PermissionCatalog.ExpensesView)]
    public async Task<IActionResult> GetCategories(CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<ExpenseCategoryDto>>.Ok(await services.Expenses.GetCategoriesAsync(ct)));

    [HttpGet("categories/{id:guid}")]
    [RequirePermission(PermissionCatalog.ExpensesView)]
    public async Task<IActionResult> GetCategory(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<ExpenseCategoryDto>.Ok(await services.Expenses.GetCategoryAsync(id, ct)));

    [HttpPost("categories")]
    [RequirePermission(PermissionCatalog.ExpensesManage)]
    public async Task<IActionResult> CreateCategory(CreateExpenseCategoryRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ExpenseCategoryDto>.Ok(
            await services.Expenses.CreateCategoryAsync(request, ct), "Category created"));

    [HttpPut("categories/{id:guid}")]
    [RequirePermission(PermissionCatalog.ExpensesManage)]
    public async Task<IActionResult> UpdateCategory(Guid id, UpdateExpenseCategoryRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ExpenseCategoryDto>.Ok(
            await services.Expenses.UpdateCategoryAsync(id, request, ct), "Category updated"));

    [HttpDelete("categories/{id:guid}")]
    [RequirePermission(PermissionCatalog.ExpensesManage)]
    public async Task<IActionResult> DeleteCategory(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Expenses.DeleteCategoryAsync(id, ct)));

    // ------------------------------------------------------------ claims

    [HttpGet]
    [RequirePermission(PermissionCatalog.ExpensesView)]
    public async Task<IActionResult> GetPaged([FromQuery] ExpenseQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<ExpenseDto>>.Ok(await services.Expenses.GetPagedAsync(query, ct)));

    [HttpGet("summary")]
    [RequirePermission(PermissionCatalog.ExpensesView)]
    public async Task<IActionResult> GetSummary(
        [FromQuery] DateOnly from, [FromQuery] DateOnly to, [FromQuery] Guid? employeeId, CancellationToken ct) =>
        Ok(ApiResponse<ExpenseSummaryDto>.Ok(await services.Expenses.GetSummaryAsync(from, to, employeeId, ct)));

    [HttpGet("{id:guid}")]
    [RequirePermission(PermissionCatalog.ExpensesView)]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<ExpenseDto>.Ok(await services.Expenses.GetAsync(id, ct)));

    [HttpPost]
    [RequirePermission(PermissionCatalog.ExpensesCreate)]
    public async Task<IActionResult> Create(
        CreateExpenseRequest request, [FromQuery] Guid? employeeId, CancellationToken ct) =>
        Ok(ApiResponse<ExpenseDto>.Ok(await services.Expenses.CreateAsync(request, employeeId, ct), "Expense saved"));

    [HttpPut("{id:guid}")]
    [RequirePermission(PermissionCatalog.ExpensesCreate)]
    public async Task<IActionResult> Update(Guid id, UpdateExpenseRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ExpenseDto>.Ok(await services.Expenses.UpdateAsync(id, request, ct), "Expense updated"));

    [HttpPost("{id:guid}/submit")]
    [RequirePermission(PermissionCatalog.ExpensesCreate)]
    public async Task<IActionResult> Submit(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<ExpenseDto>.Ok(await services.Expenses.SubmitAsync(id, ct), "Expense submitted"));

    [HttpDelete("{id:guid}")]
    [RequirePermission(PermissionCatalog.ExpensesCreate)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Expenses.DeleteAsync(id, ct)));

    [HttpPut("{id:guid}/review")]
    [RequirePermission(PermissionCatalog.ExpensesApprove)]
    public async Task<IActionResult> Review(Guid id, ReviewExpenseRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ExpenseDto>.Ok(await services.Expenses.ReviewAsync(id, request, ct)));

    [HttpPut("{id:guid}/reimburse")]
    [RequirePermission(PermissionCatalog.ExpensesManage)]
    public async Task<IActionResult> Reimburse(Guid id, ReimburseExpenseRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ExpenseDto>.Ok(await services.Expenses.ReimburseAsync(id, request, ct), "Expense reimbursed"));
}
