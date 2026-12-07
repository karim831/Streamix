using System.ComponentModel.DataAnnotations;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Auth.Jwts.Options;

public sealed record JwtOptions
{
    public const string SectionName = "Jwt";

    [Range(1, 1440)]
    public int LifeTimeInMinutes { get; init; }

    [Required, MinLength(1)]
    public required string ValidIssuer { get; init; }

    [Required, MinLength(1)]
    public required string ValidAudience { get; init; }

    [Required]
    public required string Key { get; init; }

    [AllowedValues(SecurityAlgorithms.HmacSha256, SecurityAlgorithms.HmacSha384, SecurityAlgorithms.HmacSha512)]
    public string Algorithm { get; init; } = SecurityAlgorithms.HmacSha256;
}