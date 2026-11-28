using CrystalSpace.Domain.Entities;

namespace CrystalSpace.Application.Interfaces;

public sealed record TokenPair(string AccessToken, string RefreshToken, int ExpiresInSeconds);

public interface ITokenService
{
    TokenPair CreateTokens(User user, Guid tenantId, string roleName, IEnumerable<string> permissions);
    string CreateAccessToken(User user, Guid tenantId, string roleName, IEnumerable<string> permissions);
    string CreateOpaqueToken();
}

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}

/// <summary>Transport-agnostic notification hook. The default implementation logs messages.</summary>
public interface IEmailSender
{
    Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default);
}

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
    DateOnly Today { get; }
}

public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
    public DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);
}
