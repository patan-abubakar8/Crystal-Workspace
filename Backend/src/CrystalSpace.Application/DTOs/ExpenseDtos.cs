using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using FluentValidation;

namespace CrystalSpace.Application.DTOs;



public sealed record CreateExpenseCategoryRequest(string Name, string Code, bool RequiresReceipt, decimal? MaxAmountPerClaim);



public sealed record CreateExpenseRequest(
    Guid CategoryId, string Title, string? Description, decimal Amount,
    string? Currency, DateOnly ExpenseDate, string? ReceiptUrl, bool Submit);



public sealed record ExpenseBreakdownDto(string Category, decimal Amount, int Count);



public sealed record ExpenseCategoryDto(
    Guid Id, string Name, string Code, bool RequiresReceipt, decimal? MaxAmountPerClaim,
    bool IsActive, int ExpenseCount);



public sealed record ExpenseDto(
    Guid Id, Guid EmployeeId, string EmployeeName, Guid CategoryId, string CategoryName,
    string Title, string? Description, decimal Amount, string Currency, DateOnly ExpenseDate,
    string Status, string? ReceiptUrl, DateTime? SubmittedAt, DateTime? ReviewedAt,
    string? ReviewComment, DateTime? ReimbursedAt, string? PaymentReference);



public sealed class ExpenseQuery : PageQuery
{
    public Guid? EmployeeId { get; set; }
    public Guid? CategoryId { get; set; }
    public ExpenseStatus? Status { get; set; }
    public DateOnly? FromDate { get; set; }
    public DateOnly? ToDate { get; set; }
}



public sealed record ExpenseSummaryDto(
    DateOnly From, DateOnly To, decimal TotalSubmitted, decimal TotalApproved,
    decimal TotalReimbursed, int Count, IReadOnlyList<ExpenseBreakdownDto> ByCategory);



public sealed record ReimburseExpenseRequest(string? PaymentReference);



public sealed record ReviewExpenseRequest(string Decision, string? Comment);



public sealed record UpdateExpenseCategoryRequest(string Name, string Code, bool RequiresReceipt, decimal? MaxAmountPerClaim, bool IsActive);



public sealed record UpdateExpenseRequest(
    Guid CategoryId, string Title, string? Description, decimal Amount,
    DateOnly ExpenseDate, string? ReceiptUrl);
