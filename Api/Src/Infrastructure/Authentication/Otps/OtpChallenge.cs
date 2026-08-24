namespace Infrastructure.Authentication.Otps;

public class OtpChallenge
{
    public string Destination { get; set; } = null!;
    public string CodeHash { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public int Attempts { get; set; }
}