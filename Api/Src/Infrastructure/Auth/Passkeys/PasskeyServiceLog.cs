using Microsoft.Extensions.Logging;

namespace Infrastructure.Auth.Passkeys;

internal sealed partial class PasskeyManager
{
    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "Passkey attestation failed for {UserId}: {Reason}")]
    private partial void LogAttestationFailed(Guid userId, string? reason);

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "Passkey assertion failed: {Reason}")]
    private partial void LogAssertionFailed(string? reason);
}
