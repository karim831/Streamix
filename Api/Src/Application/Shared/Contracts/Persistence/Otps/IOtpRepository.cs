namespace Application.Shared.Contracts.Persistence.Otps;

public interface IOtpRepository
{
    Task StoreAsync(string email,string codeHash,CancellationToken ct);

    Task<string?> GetAsync(string email, CancellationToken ct);
    Task<string?> ConsumeAsync(string email, string codeHash, CancellationToken ct);
}