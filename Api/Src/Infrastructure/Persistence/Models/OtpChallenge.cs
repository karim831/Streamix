namespace Infrastructure.Persistence.Models;

public class OtpChallenge
{
    public string Email { get; set; } = null!;
    public string CodeHash { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public int Attempts { get; set; }
}