using Domain.Identity.Users;

namespace Domain.Identity.Sessions;

public class Session
{
    public Guid Id { get; set; }
    public string SecretHash { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public Guid UserId { get; set; }

    public User User { get; set; } = null!;
}