using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using FluentValidation;

namespace CrystalSpace.Application.DTOs;



public sealed record AnnouncementDto(
    Guid Id, string Title, string Body, string Audience, bool IsPublished, bool IsPinned,
    DateTime? PublishedAt, DateTime? ExpiresAt, DateTime CreatedAt);



public sealed record CreateAnnouncementRequest(
    string Title, string Body, AnnouncementAudience Audience, bool IsPinned, DateTime? ExpiresAt);



public sealed record CreateCustomerRequest(
    string Name, string? ContactName, string Email, string? Phone, string? Company,
    string? Address, string? TaxId, string? Notes);



public sealed record CustomerDto(
    Guid Id, string Name, string? ContactName, string Email, string? Phone, string? Company,
    string? Address, string? TaxId, string? Notes, bool IsActive, int ProjectCount, DateTime CreatedAt);



public sealed record NotificationDto(
    Guid Id, string Title, string Message, string Type, bool IsRead, string? Link, DateTime CreatedAt);



public sealed record UpdateAnnouncementRequest(
    string Title, string Body, AnnouncementAudience Audience, bool IsPinned, DateTime? ExpiresAt);



public sealed record UpdateCustomerRequest(
    string Name, string? ContactName, string Email, string? Phone, string? Company,
    string? Address, string? TaxId, string? Notes, bool IsActive);
