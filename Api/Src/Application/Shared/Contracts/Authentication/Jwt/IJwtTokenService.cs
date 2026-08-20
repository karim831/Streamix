namespace Application.Shared.Contracts.Authentication.Jwt;

public interface IJwtTokenService
{
    JwtToken GenerateToken(JwtClaims tokenContext);
}