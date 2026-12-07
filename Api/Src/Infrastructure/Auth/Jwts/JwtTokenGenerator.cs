using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.Shared.Contracts.Authentication.Jwt;
using Infrastructure.Auth.Jwts.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Auth.Jwts;

internal sealed class JwtTokenGenerator(
    IOptions<JwtOptions> options,
    SigningCredentials credentials) : IJwtTokenGenerator
{
    private JwtOptions JwtOptions => options.Value;
    
    public JwtToken GenerateToken(JwtClaims tokenContext)
    {
        var expDate = DateTimeOffset.UtcNow.AddMinutes(JwtOptions.LifeTimeInMinutes);

        var claims = new List<Claim>
        {
            new (AppClaimTypes.NameIdentifier, tokenContext.UserId.ToString()),
            new (AppClaimTypes.SessionId, tokenContext.Sid.ToString()),
            new (AppClaimTypes.Email, tokenContext.Email),
            new (AppClaimTypes.SecurityStamp, tokenContext.SecurityStamp)
        };

        claims.AddRange(
            tokenContext.Roles
                .Select(r => new Claim(AppClaimTypes.Role, r)));
        
        var securityToken = new JwtSecurityToken(
            issuer: JwtOptions.ValidIssuer,
            audience: JwtOptions.ValidAudience,
            claims: claims,
            expires: expDate.UtcDateTime,
            signingCredentials: credentials);

        var tokenValue = new JwtSecurityTokenHandler()
            .WriteToken(securityToken);

        return new JwtToken(tokenValue, expDate);
    }
}