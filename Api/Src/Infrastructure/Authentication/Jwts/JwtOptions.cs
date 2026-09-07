using System.ComponentModel.DataAnnotations;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Authentication.Jwts;

public sealed class JwtOptions{
    public const string SectionName = "Jwt";

    public int LifeTimeInMinutes {get; init;}
    public required string ValidIssuer {get; init;}
    public required string ValidAudience {get; init;}
    public required string Key {get; init;}

    [AllowedValues(SecurityAlgorithms.HmacSha256, SecurityAlgorithms.HmacSha384, SecurityAlgorithms.HmacSha512)]
    public string Algorithm { get; init; } = SecurityAlgorithms.HmacSha256;
}