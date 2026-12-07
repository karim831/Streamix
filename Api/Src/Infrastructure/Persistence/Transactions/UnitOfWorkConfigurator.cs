using Application.Shared.Contracts.Configurators;
using Application.Shared.Contracts.Persistence.UnitOfWork;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence.Transactions;

internal sealed class UnitOfWorkConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
    }
}