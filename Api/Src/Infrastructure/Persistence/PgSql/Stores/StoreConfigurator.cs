using Application.Shared.Contracts.Configurators;
using Infrastructure.Persistence.PgSql.Stores.Sessions;
using Infrastructure.Persistence.PgSql.Stores.Users;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence.PgSql.Stores;

internal sealed class StoreConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<SessionStore>();
        services.AddScoped<AppUserStore>();
    }
}