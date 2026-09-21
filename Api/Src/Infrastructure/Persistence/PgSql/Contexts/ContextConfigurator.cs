using Application.Shared.Contracts.Configurators;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence.PgSql.Contexts;

internal sealed class ContextConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        var connection = configuration.GetConnectionString(ConnectionStrings.Database);
        services.AddDbContext<AppDbContext>(ops => ops.UseNpgsql(connection));
    }
}