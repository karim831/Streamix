using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Auth.Identity.Normalizers;

public class LowerInvariantLookupNormalizer : ILookupNormalizer
{
    [return: NotNullIfNotNull("name")]
    public string? NormalizeName(string? name)
    {
        if (name == null)
        {
            return null;
        }
        return name.Normalize().ToLowerInvariant();
    }

    [return: NotNullIfNotNull("email")]
    public string? NormalizeEmail(string? email) => NormalizeName(email);
}