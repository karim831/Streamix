using Application.Shared.Contracts.Persistence;
using Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
namespace Infrastructure.Persistence;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddPersistenceServices(IConfiguration configuration)
            => services.AddDatabaseContext(configuration)
                .AddUnitOfWork();

        private IServiceCollection AddDatabaseContext(IConfiguration configuration)
        {
            var connection = configuration.GetConnectionString(Database.Name);
            services.AddDbContext<AppDbContext>(ops => ops.UseNpgsql(connection));
            
            return services;
        }

        public IServiceCollection AddUnitOfWork()
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
    
    
    private static class Database
    {
        public const string Name = "PgSql";
    }
}