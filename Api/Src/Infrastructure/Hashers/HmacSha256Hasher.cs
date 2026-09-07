using System.Security.Cryptography;
using System.Text;
using Application.Shared.Contracts.Authentication.Otps;
using Application.Shared.Contracts.Authentication.Sessions;
using Microsoft.Extensions.Options;

namespace Infrastructure.Hashers;

internal sealed class HmacSha256Hasher(IOptions<HasherOptions> options) : IOtpHasher, ISessionTokenHasher
{
    private readonly byte[] _key = Convert.FromBase64String(options.Value.Key);

    public string Hash(string secret)
    {
        var hash = ComputeHash(secret);

        return Convert.ToBase64String(hash);
    }

    public bool Verify(string storedHash, string secret)
    {
        var expectedHash = Convert.FromBase64String(storedHash);
        var actualHash = ComputeHash(secret);

        return CryptographicOperations.FixedTimeEquals(
            actualHash,
            expectedHash);
    }

    private byte[] ComputeHash(string secret)
    {
        var secretBytes = Encoding.UTF8.GetBytes(secret);

        return HMACSHA256.HashData(_key, secretBytes);
    }
}