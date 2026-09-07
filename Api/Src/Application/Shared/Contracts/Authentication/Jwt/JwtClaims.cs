namespace Application.Shared.Contracts.Authentication.Jwt;

public record JwtClaims(
    Guid UserId,
    Guid Sid,
    string Email,
    string SecurityStamp)
{
    public readonly IReadOnlyList<string> Roles = [];
};