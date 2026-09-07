using Domain.Identity.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.Shared.Extensions;

public static class UserManagerExtensions
{
    public static async Task<bool> ExistsByEmailAsync(
        this UserManager<User> userManager, 
        string email,
        CancellationToken ct) 
        => await userManager.Users.AnyAsync(u => u.Email == email, cancellationToken: ct);
}