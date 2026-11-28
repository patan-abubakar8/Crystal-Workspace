using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using FluentValidation;

namespace CrystalSpace.Application.DTOs;



public sealed record AuthSessionDto(
    string AccessToken,
    string RefreshToken,
    int ExpiresIn,
    UserDto User,
    TenantSummaryDto? Tenant,
    IReadOnlyList<string> Permissions,
    Guid? EmployeeId);



public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);



public sealed record ForgotPasswordRequest(string Email);



public sealed record ForgotPasswordResponse(string Message, string? ResetToken);



public sealed record LoginRequest(string Email, string Password);



public sealed record MeDto(
    UserDto User,
    TenantSummaryDto? Tenant,
    Guid? EmployeeId,
    IReadOnlyList<string> Permissions);



public sealed record OtpChallengeResponse(string Message, string? Code, DateTime? ExpiresAt);



public sealed record RefreshTokenRequest(string RefreshToken);



public sealed record RegisterTenantRequest(
    string CompanyName,
    string Slug,
    string OwnerName,
    string Email,
    string Password,
    string? PlanSlug = null,
    int? EmployeeCount = null,
    string? Phone = null,
    string? Country = null);



public sealed record ResetPasswordRequest(string Token, string NewPassword);



public sealed record SendOtpRequest(string Email);



public sealed record VerifyOtpRequest(string Email, string Code);



public sealed record CreateIpRuleRequest(string IpAddress, string? Label, DateTime? ExpiresAt);



public sealed record IpRuleDto(Guid Id, string IpAddress, string? Label, bool IsActive, DateTime? ExpiresAt);
