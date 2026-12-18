using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Application.DTOs;

// ---------------------------------------------------------------- document upload

/// <summary>
/// Command built by the controller from a multipart upload. The application layer
/// stays free of ASP.NET Core types; the controller reads the form and materialises
/// the bytes.
/// </summary>
public sealed record UploadEmployeeDocumentCommand(
    DocumentType Type,
    string Title,
    string FileName,
    string? ContentType,
    byte[] Content,
    DateTime? IssuedAt,
    DateTime? ExpiresAt,
    string? Notes);

/// <summary>A stored document ready to be streamed back to an authorised caller.</summary>
public sealed record EmployeeDocumentFileDto(byte[] Content, string ContentType, string FileName);

// ---------------------------------------------------------------- checklists

public sealed record EmployeeChecklistTaskDto(
    Guid Id, string Title, string? Description, string Category, string Owner,
    string Status, int SortOrder, DateOnly? DueDate, bool IsRequired,
    DateTime? CompletedAt, string? CompletedBy, string? Notes);

public sealed record EmployeeChecklistDto(
    Guid Id, string Kind, string Status, string? TemplateName,
    DateOnly StartDate, DateOnly? DueDate, DateTime? CompletedAt, DateTime CreatedAt,
    int TotalTasks, int CompletedTasks, int RequiredTasks, int RequiredCompletedTasks,
    int Progress, IReadOnlyList<EmployeeChecklistTaskDto> Tasks);

public sealed record ChecklistTemplateItemRequest(
    string Title, string? Description, string Category, ChecklistOwner Owner,
    DateOnly? DueDate, bool IsRequired);

public sealed record StartEmployeeChecklistRequest(
    ChecklistKind Kind, DateOnly? StartDate, DateOnly? DueDate, string? TemplateName,
    string? Notes, IReadOnlyList<ChecklistTemplateItemRequest>? Items);

public sealed record UpdateChecklistTaskRequest(
    string? Title, string? Description, string? Category, ChecklistOwner? Owner,
    ChecklistItemStatus? Status, DateOnly? DueDate, bool? IsRequired, string? Notes);

public sealed record AddChecklistTaskRequest(
    string Title, string? Description, string Category, ChecklistOwner Owner,
    DateOnly? DueDate, bool IsRequired, string? Notes);
