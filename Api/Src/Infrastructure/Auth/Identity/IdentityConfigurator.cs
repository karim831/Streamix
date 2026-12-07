using Application.Shared.Contracts.Configurators;
using Application.Shared.Contracts.Authentication.Users;
using Core.Entities.Identity;
using Infrastructure.Auth.Identity.Normalizers;
using Infrastructure.Auth.Jwts;
using Infrastructure.Persistence.PgSql.Contexts;
using Infrastructure.Persistence.PgSql.Stores;
using Infrastructure.Persistence.PgSql.Stores.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Infrastructure.Auth.Identity;

internal sealed class IdentityConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        ConfigureIdentity(services);
        ConfigureIdentityOverrides(services);
        services.TryAddScoped<IUserManager, UserManagerAdapter>();
    }

    private static void ConfigureIdentity(IServiceCollection services)
    {
        services.AddIdentityCore<User>(ops =>
            {
                ops.ClaimsIdentity.UserIdClaimType = AppClaimTypes.NameIdentifier;
                ops.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddUserStore<AppUserStore>()
            .AddEntityFrameworkStores<AppDbContext>();

        services.TryAddScoped<SignInManager<User>>();
    }
    

    private static void ConfigureIdentityOverrides(IServiceCollection services)
    {
        services.RemoveAll<IUserValidator<User>>();
        services.RemoveAll<IPasswordValidator<User>>();
        services.RemoveAll<ILookupNormalizer>();

        services.TryAddSingleton<ILookupNormalizer, LowerInvariantLookupNormalizer>();
    }
}
