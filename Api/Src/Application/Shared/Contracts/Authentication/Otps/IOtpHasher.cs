namespace Application.Shared.Contracts.Authentication.Otps;

public interface IOtpHasher
{
    string Hash(string code);
}