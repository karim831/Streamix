using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Shared.Contracts.Configurators;

public interface IConfigurator
{
    void Configure(IServiceCollection services, IConfiguration configuration);
}