namespace Application.Shared.Contracts.Authentication.Sessions;

public record GeneratedSessionToken(string Secret, DateTime ExpiresAt);