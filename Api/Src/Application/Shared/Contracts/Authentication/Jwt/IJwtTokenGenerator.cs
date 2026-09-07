namespace Application.Shared.Contracts.Authentication.Jwt;

public interface IJwtTokenGenerator
{
    JwtToken GenerateToken(JwtClaims tokenContext);
}