namespace Core.Entities.Identity;

public class Otp
{
    public string Destination { get; init; } = null!;
    public string CodeHash { get; init; } = null!;
    public DateTimeOffset ExpiresAt { get; init; }
    public int MaxAttempts { get; set; }
};