using Application.Shared.Contracts.Configurators;
using Infrastructure.Persistence.PgSql.Stores.Sessions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence.PgSql.Stores;

internal sealed class PgSqlStoreConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<SessionStore>();
    }
}