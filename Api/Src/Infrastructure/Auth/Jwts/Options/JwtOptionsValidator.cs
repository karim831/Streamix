using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Auth.Jwts.Options;

internal sealed class JwtOptionsValidator : IValidateOptions<JwtOptions>
{
    public ValidateOptionsResult Validate(string? name, JwtOptions options)
    {
        var minKeyBytes = options.Algorithm switch
        {
            SecurityAlgorithms.HmacSha256 => 32,
            SecurityAlgorithms.HmacSha384 => 48,
            SecurityAlgorithms.HmacSha512 => 64,
            _ => 32
        };

        var buffer = new byte[options.Key.Length];
        try
        {
            if (!Convert.TryFromBase64String(options.Key, buffer, out var keyBytes))
                return ValidateOptionsResult.Fail("must be a valid Base64 string.");
            
            return keyBytes < minKeyBytes
                ? ValidateOptionsResult.Fail(
                    $"Jwt:Key must be at least {minKeyBytes} bytes for {options.Algorithm} (got {keyBytes}).")
                : ValidateOptionsResult.Success;
        }
        finally
        {
            CryptographicOperations.ZeroMemory(buffer);
        }
    }
}