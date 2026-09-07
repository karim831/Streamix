namespace Application.Shared.Contracts.Authentication.Otps;

public record OtpGenerated(string Code, DateTime ExpiresAt, int MaxAttempts);