namespace Core.Entities.Identity;

public class Session
{
    public Guid Id { get; set; }
    public string SecretHash { get; set; } = null!;
    public DateTimeOffset ExpiresAt { get; set; }
    public Guid UserId { get; set; }

    public User User { get; set; } = null!;
}