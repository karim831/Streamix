using Core.Entities.Identity;
using Infrastructure.Persistence.PgSql.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.PgSql.Stores.Users;

internal sealed class AppUserStore : UserStore<User, IdentityRole<Guid>, AppDbContext, Guid>
{
    public AppUserStore(AppDbContext context, IdentityErrorDescriber? describer = null) : base(context, describer)
    {
        AutoSaveChanges = false;
    }

    public async Task<bool> ExistsByEmailAsync(string normalizedEmail, CancellationToken ct) =>
        await Context.Users
            .AnyAsync(u => u.NormalizedEmail == normalizedEmail, cancellationToken: ct);


    public async Task<User?> FindWithPasskeyByEmailAsync(string normalizedEmail, CancellationToken ct) => 
        await Context.Users
            .AsNoTracking()
            .Where(u => u.NormalizedEmail == normalizedEmail)
            .Where(u => Context.UserPasskeys.Any(p => p.UserId == u.Id))
            .FirstOrDefaultAsync(ct);
}