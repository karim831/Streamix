namespace Infrastructure.Persistence.Redis.Stores.Otps;

public record Otp(string Destination, string CodeHash, DateTime ExpiresAt, int MaxAttempts);