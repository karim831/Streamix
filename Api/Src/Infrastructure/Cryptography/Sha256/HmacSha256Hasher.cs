using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace Infrastructure.Cryptography.Sha256;

internal sealed class HmacSha256Hasher(IOptions<HmacSha256HasherOptions> options) 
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