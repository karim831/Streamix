using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Shared.Contracts.Authentication.Jwt;
using Infrastructure.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Authentication.Jwt;

internal sealed class JwtTokenService(IOptions<JwtOptions> options) : IJwtTokenService
{
    private readonly JwtOptions _jwtOptions = options.Value;
    
    public JwtToken GenerateToken(JwtClaims tokenContext)
    {
        var expDate = DateTime.UtcNow.AddMinutes(_jwtOptions.LifeTimeInMinutes);

        var claims = new List<Claim>
        {
            new (ClaimTypes.NameIdentifier, tokenContext.UserId.ToString()),
            new (ClaimTypes.Email, tokenContext.Email),
        };

        claims.AddRange(
            tokenContext.Roles
                .Select(r => new Claim(ClaimTypes.Role, r)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Key));

        var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        
        var securityToken = new JwtSecurityToken(
            issuer: _jwtOptions.ValidIssuer,
            audience: _jwtOptions.ValidIssuer,
            claims: claims,
            expires: expDate,
            signingCredentials: cred);

        var tokenValue = new JwtSecurityTokenHandler()
            .WriteToken(securityToken);

        return new JwtToken(tokenValue, _jwtOptions.LifeTimeInMinutes);
    }
}