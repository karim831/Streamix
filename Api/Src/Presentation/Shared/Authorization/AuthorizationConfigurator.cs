using Application.Shared.Contracts.Configurators;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Presentation.Shared.Authentication.Jwt;
using Presentation.Shared.Authorization.PasskeyChallenge;

namespace Presentation.Shared.Authorization;

internal sealed class AuthorizationConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthorizationBuilder()
            .AddPolicy(PasskeyChallengeRequirement.AttestationPolicy, policy => policy
                .RequireAuthenticatedUser()
                .AddAuthenticationSchemes(JwtSchemes.AuthenticationScheme)
                .AddRequirements(new PasskeyChallengeRequirement(PasskeyOperations.Attestation)))
            .AddPolicy(PasskeyChallengeRequirement.AssertionPolicy, policy => policy
                .AddRequirements(new PasskeyChallengeRequirement(PasskeyOperations.Assertion)));

        services.AddSingleton<IAuthorizationHandler, PasskeyChallengeAuthorizationHandler>();
        services.AddSingleton<IPolicyFailureWriter, PasskeyChallengeFailureWriter>();
        
        services.Replace(ServiceDescriptor.Singleton<
            IAuthorizationMiddlewareResultHandler,
            PolicyAwareMiddlewareResultHandler>());
    }
}

