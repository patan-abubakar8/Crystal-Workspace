using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CrystalSpace.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(IUnitOfService services) : ControllerBase
{
    [HttpPost("register-tenant")]
    [AllowAnonymous]
    [EnableRateLimiting("Auth")]
    public async Task<IActionResult> RegisterTenant(RegisterTenantRequest request, CancellationToken ct) =>
        Ok(ApiResponse<AuthSessionDto>.Ok(
            await services.Auth.RegisterTenantAsync(request, ct), "Workspace created"));

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("Auth")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct) =>
        Ok(ApiResponse<AuthSessionDto>.Ok(await services.Auth.LoginAsync(request, ct), "Signed in"));

    [HttpPost("refresh")]
    [AllowAnonymous]
    [EnableRateLimiting("Auth")]
    public async Task<IActionResult> Refresh(RefreshTokenRequest request, CancellationToken ct) =>
        Ok(ApiResponse<AuthSessionDto>.Ok(await services.Auth.RefreshAsync(request.RefreshToken, ct)));

    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout(RefreshTokenRequest request, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Auth.LogoutAsync(request.RefreshToken, ct)));

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me(CancellationToken ct) =>
        Ok(ApiResponse<MeDto>.Ok(await services.Auth.MeAsync(ct)));

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Auth.ChangePasswordAsync(request, ct)));

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    [EnableRateLimiting("Auth")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ForgotPasswordResponse>.Ok(
            await services.Auth.ForgotPasswordAsync(request.Email, ct)));

    [HttpPost("reset-password")]
    [AllowAnonymous]
    [EnableRateLimiting("Auth")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Auth.ResetPasswordAsync(request, ct)));

    [HttpPost("otp/send")]
    [AllowAnonymous]
    [EnableRateLimiting("Auth")]
    public async Task<IActionResult> SendOtp(SendOtpRequest request, CancellationToken ct) =>
        Ok(ApiResponse<OtpChallengeResponse>.Ok(await services.Auth.SendOtpAsync(request.Email, ct)));

    [HttpPost("otp/verify")]
    [AllowAnonymous]
    [EnableRateLimiting("Auth")]
    public async Task<IActionResult> VerifyOtp(VerifyOtpRequest request, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Auth.VerifyOtpAsync(request, ct)));

    [HttpGet("ip-rules")]
    [Authorize]
    public async Task<IActionResult> GetIpRules(CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<IpRuleDto>>.Ok(await services.Auth.ListIpRulesAsync(ct)));

    [HttpPost("ip-rules")]
    [Authorize]
    public async Task<IActionResult> CreateIpRule(CreateIpRuleRequest request, CancellationToken ct) =>
        Ok(ApiResponse<IpRuleDto>.Ok(await services.Auth.CreateIpRuleAsync(request, ct)));

    [HttpDelete("ip-rules/{id:guid}")]
    [Authorize]
    public async Task<IActionResult> DeleteIpRule(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Auth.DeleteIpRuleAsync(id, ct)));
}
