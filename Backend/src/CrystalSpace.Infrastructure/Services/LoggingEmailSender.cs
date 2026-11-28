using CrystalSpace.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace CrystalSpace.Infrastructure.Services;

/// <summary>
/// Default notification hook: logs the message instead of sending email. Swap the
/// registration for a real provider without touching application code.
/// </summary>
public sealed class LoggingEmailSender(ILogger<LoggingEmailSender> logger) : IEmailSender
{
    public Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "Outbound message queued. To: {Recipient} | Subject: {Subject} | Body: {Body}",
            to, subject, body);

        return Task.CompletedTask;
    }
}
