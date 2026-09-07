namespace Application.Shared.Contracts.Authentication.Otps;

public interface IOtpHasher
{
    string Hash(string secret);
    bool Verify(string storedHash, string secret);
}