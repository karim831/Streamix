namespace Application.Shared.Contracts.Authentication.Jwt;

public record JwtToken(string Value, DateTimeOffset ExpiresAt);