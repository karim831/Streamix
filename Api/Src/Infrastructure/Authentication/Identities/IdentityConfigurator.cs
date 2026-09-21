using Application.Shared.Contracts.Configurators;
using Domain.Identity.Users;
using Infrastructure.Persistence.PgSql.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Infrastructure.Authentication.Identities;

internal sealed class IdentityConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddIdentityCore<User>(ops =>
            {
                ops.Lockout = new LockoutOptions()
                {
                    AllowedForNewUsers = false
                };
            })
            .AddEntityFrameworkStores<AppDbContext>();

        services.RemoveAll<IUserValidator<User>>();
        services.RemoveAll<IPasswordValidator<User>>();
    }
}