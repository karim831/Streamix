namespace Application.Shared.Contracts.Authentication.Sessions;

public interface ISessionTokenHasher
{
    string Hash(string secret);
    bool Verify(string storedHash, string secret);
}