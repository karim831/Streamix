namespace Application.Shared.Contracts.Persistence.Otps;

public interface IOtpRepository
{
    Task StoreAsync(string destination,string codeHash,CancellationToken ct);

    Task<string?> ConsumeAsync(string destination, string codeHash, CancellationToken ct);
}