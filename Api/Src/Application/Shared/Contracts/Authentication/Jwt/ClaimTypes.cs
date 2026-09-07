namespace Application.Shared.Contracts.Authentication.Jwt;

public static class JwtClaimTypes
{
    public const string NameIdentifier = "id";
    public const string SessionId = "sid";
    public const string Email = "email";
    public const string Role = "role";
    public const string SecurityStamp = "security-stamp";
}