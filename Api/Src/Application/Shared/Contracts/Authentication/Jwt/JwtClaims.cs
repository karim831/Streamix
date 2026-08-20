namespace Application.Shared.Contracts.Authentication.Jwt;

public record JwtClaims(
    Guid UserId,
    string Email,
    IReadOnlyList<string> Roles
);