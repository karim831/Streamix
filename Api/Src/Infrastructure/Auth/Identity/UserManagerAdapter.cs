using Application.Shared.Contracts.Authentication.Users;
using Core.Entities.Identity;
using Infrastructure.Persistence.PgSql.Stores.Users;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Auth.Identity;

internal sealed class UserManagerAdapter(
    UserManager<User> userManager,
    AppUserStore userStore) : IUserManager
{
    public string NormalizeEmail(string email) =>
        userManager.KeyNormalizer.NormalizeEmail(email)!;

    public async Task<User?> FindByEmailAsync(string normalizedEmail) =>
        await userManager.FindByEmailAsync(normalizedEmail);

    public async Task<User?> FindByIdAsync(string userId) =>
        await userManager.FindByIdAsync(userId);

    public async Task<User?> FindWithPasskeyByEmailAsync(string normalizedEmail, CancellationToken ct) => 
    await userStore.FindWithPasskeyByEmailAsync(normalizedEmail, ct);

    public async Task CreateAsync(User user) =>
        _ = await userManager.CreateAsync(user);

    public async Task<int> GetPasskeyCountAsync(User user) =>
        (await userManager.GetPasskeysAsync(user)).Count;

    public async Task<bool> ExistsByEmailAsync(string normalizedEmail, CancellationToken ct) =>
        await userStore.ExistsByEmailAsync(normalizedEmail, ct);
}
