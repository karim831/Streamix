using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace Core.DataAnnotations;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class Base64KeyAttribute(int minBytes) : ValidationAttribute
{
    public int MinBytes { get; } = minBytes;

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null or "")
            return ValidationResult.Success;

        if (value is not string key)
            return Fail(validationContext, "must be a string.");

        var buffer = new byte[key.Length];

        try
        {
            if (!Convert.TryFromBase64String(key, buffer, out var decodedBytes))
                return Fail(validationContext, "must be a valid Base64 string.");

            return decodedBytes < MinBytes
                ? Fail(validationContext, $"must decode to at least {MinBytes} bytes (got {decodedBytes}).")
                : ValidationResult.Success;
        }
        finally
        {
            CryptographicOperations.ZeroMemory(buffer);
        }
    }

    private static ValidationResult Fail(ValidationContext context, string reason)
        => new($"{context.DisplayName} {reason}",
            context.MemberName is null ? null : [context.MemberName]);
}