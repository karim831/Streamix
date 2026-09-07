namespace Application.Shared.Contracts.Persistence.Otps;

public interface IOtpStore
{
    Task StoreAsync(
        string destination,
        string codeHash,
        DateTime expiresAt,
        int maxAttempts,
        CancellationToken ct);

    Task<string?> ConsumeAsync(string destination, CancellationToken ct);
}