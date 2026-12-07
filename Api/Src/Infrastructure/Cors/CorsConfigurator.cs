using Application.Shared.Contracts.Configurators;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Infrastructure.Cors;

internal sealed class CorsConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddCors();
        services.AddOptions<AppCorsOptions>()
            .Bind(configuration.GetSection(AppCorsOptions.SectionName))
            .ValidateOnStart();
        
        services.AddSingleton<IValidateOptions<AppCorsOptions>, AppCorsOptionsValidator>();
        services.AddSingleton<ICorsPolicyProvider, AppCorsPolicyProvider>();
    }
}