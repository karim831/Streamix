using Application.Shared.Contracts.Authentication.Contexts;
using Application.Shared.Contracts.Configurators;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Auth.Contexts;

internal sealed class UserContextConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IUserContext, UserContext>();
    }
}