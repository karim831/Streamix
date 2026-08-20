using Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace Infrastructure.Persistence;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddPersistenceServices(IConfiguration configuration)
            => services.AddDatabaseContext(configuration);

        private IServiceCollection AddDatabaseContext(IConfiguration configuration)
        {
            var connection = configuration.GetConnectionString(Database.Name);
            services.AddDbContext<AppDbContext>(ops => ops.UseNpgsql(connection));
            
            return services;
        }
    }
    
    
    private static class Database
    {
        public const string Name = "PgSql";
    }
}