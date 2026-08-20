using System.Security.Cryptography;
using System.Text;
using Application.Shared.Contracts.Authentication.Otps;
using Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace Infrastructure.Authentication.Otps;

internal sealed class OtpHasher(IOptions<OtpOptions> options) : IOtpHasher
{
    private readonly string _key = options.Value.Key;

    private byte[] KeyBytes => Convert.FromBase64String(_key);
    
    public string Hash(string code)
    {
        var bytesHash = BytesHash(code);
        return Convert.ToBase64String(bytesHash);
    }

    public bool Verify(string codeHash, string code)
    {
        var storedHash = Convert.FromBase64String(codeHash);
        var computedHash = BytesHash(code);
        
        return CryptographicOperations.FixedTimeEquals(computedHash, storedHash);
    }

    private byte[] BytesHash(string code)
    {
        var codeBytes = Encoding.UTF8.GetBytes(code);

        return HMACSHA256.HashData(KeyBytes, codeBytes);
    }
}