using Core.Entities.Identity;

namespace Application.Shared.Contracts.Authentication.Users;

public interface IUserManager
{
    string NormalizeEmail(string email);

    Task<User?> FindByEmailAsync(string normalizedEmail);

    Task<User?> FindByIdAsync(string userId);
    Task<User?> FindWithPasskeyByEmailAsync(string normalizedEmail, CancellationToken ct);

    Task CreateAsync(User user);

    Task<int> GetPasskeyCountAsync(User user);

    Task<bool> ExistsByEmailAsync(string normalizedEmail, CancellationToken ct);
}
