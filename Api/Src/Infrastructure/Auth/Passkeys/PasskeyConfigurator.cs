using Application.Shared.Contracts.Authentication.Passkeys;
using Application.Shared.Contracts.Configurators;
using Application.Shared.Options;
using Core.Entities.Identity;
using Infrastructure.Cors;
using Infrastructure.Persistence.PgSql.Stores;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace Infrastructure.Auth.Passkeys;

internal sealed class PasskeyConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.TryAddScoped<IPasskeyManager, PasskeyManager>();

        services.TryAddScoped<IPasskeyHandler<User>, PasskeyHandler<User>>();

        services.AddOptions<PasskeyOptions>()
            .BindConfiguration(PasskeyOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<IdentityPasskeyOptions>()
            .Configure<IOptions<AppCorsOptions>>((ops, corsAccessor) =>
            {
                var cors = corsAccessor.Value;
                ops.ServerDomain = cors.ServerDomain;
                ops.ValidateOrigin = context => ValueTask.FromResult(
                    !context.CrossOrigin && cors.Origins.Any(origin =>
                        origin.AllowPasskeys &&
                        string.Equals(origin.Origin, context.Origin, StringComparison.OrdinalIgnoreCase)));
            })
            .ValidateOnStart();

        services.TryAddSingleton<
            IValidateOptions<IdentityPasskeyOptions>,
            IdentityPasskeyOptionsValidator>();
    }
}
