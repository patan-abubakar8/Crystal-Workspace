using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Domain.Common;

namespace CrystalSpace.Application.Interfaces.Services;

public interface IAuthService
{
    Task<AuthSessionDto> RegisterTenantAsync(RegisterTenantRequest request, CancellationToken ct = default);
    Task<AuthSessionDto> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<AuthSessionDto> RefreshAsync(string refreshToken, CancellationToken ct = default);
    Task<OperationResult> LogoutAsync(string refreshToken, CancellationToken ct = default);
    Task<MeDto> MeAsync(CancellationToken ct = default);
    Task<OperationResult> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default);
    Task<ForgotPasswordResponse> ForgotPasswordAsync(string email, CancellationToken ct = default);
    Task<OperationResult> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct = default);
    Task<OtpChallengeResponse> SendOtpAsync(string email, CancellationToken ct = default);
    Task<OperationResult> VerifyOtpAsync(VerifyOtpRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<IpRuleDto>> ListIpRulesAsync(CancellationToken ct = default);
    Task<IpRuleDto> CreateIpRuleAsync(CreateIpRuleRequest request, CancellationToken ct = default);
    Task<OperationResult> DeleteIpRuleAsync(Guid id, CancellationToken ct = default);
}
