using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Shared.Contracts.Authentication.Jwt;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Authentication.Jwts;

internal sealed class JwtTokenGenerator(
    IOptions<JwtOptions> options,
    SigningCredentials credentials) : IJwtTokenGenerator
{
    private readonly JwtOptions _jwtOptions = options.Value;
    
    public JwtToken GenerateToken(JwtClaims tokenContext)
    {
        var expDate = DateTime.UtcNow.AddMinutes(_jwtOptions.LifeTimeInMinutes);

        var claims = new List<Claim>
        {
            new (JwtClaimTypes.NameIdentifier, tokenContext.UserId.ToString()),
            new (JwtClaimTypes.SessionId, tokenContext.Sid.ToString()),
            new (JwtClaimTypes.Email, tokenContext.Email),
            new (JwtClaimTypes.SecurityStamp, tokenContext.SecurityStamp)
        };

        claims.AddRange(
            tokenContext.Roles
                .Select(r => new Claim(JwtClaimTypes.Role, r)));
        
        var securityToken = new JwtSecurityToken(
            issuer: _jwtOptions.ValidIssuer,
            audience: _jwtOptions.ValidAudience,
            claims: claims,
            expires: expDate,
            signingCredentials: credentials);

        var tokenValue = new JwtSecurityTokenHandler()
            .WriteToken(securityToken);

        return new JwtToken(tokenValue, expDate);
    }
}