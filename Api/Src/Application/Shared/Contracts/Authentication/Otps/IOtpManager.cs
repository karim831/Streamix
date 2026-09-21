namespace Application.Shared.Contracts.Authentication.Otps;

public interface IOtpManager
{
    Task<string> CreateAsync(string destination, CancellationToken ct);
    Task<bool> VerifyAsync(string destination, string code, CancellationToken ct);
}