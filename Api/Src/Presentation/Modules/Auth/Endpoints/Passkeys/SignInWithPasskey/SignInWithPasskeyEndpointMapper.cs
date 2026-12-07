using Application.Handlers.Auth.Passkeys.SignInWithPasskey;
using Application.Handlers.Auth.Shared.Responses;
using Application.Shared.Contracts.Handlers;
using Microsoft.AspNetCore.Http.HttpResults;
using Presentation.Shared.Authorization.PasskeyChallenge;
using Presentation.Shared.Cookies.Sessions;
using Presentation.Shared.Endpoints;
using Presentation.Shared.Results;
using Presentation.Shared.Results.ErrorResults;

namespace Presentation.Modules.Auth.Endpoints.Passkeys.SignInWithPasskey;

internal sealed class SignInWithPasskeyEndpointMapper : IEndpointMapper<AuthEndpointGroupMapper>
{
    public void MapEndpoint(IEndpointRouteBuilder parent)
    {
        parent.MapPost("/passkey/assertion", Endpoint)
            .RequireAuthorization(PasskeyChallengeRequirement.AssertionPolicy)
            .Produces<AuthenticatedResponse>(StatusCodes.Status201Created)
            .Produces<ApiErrorResult>(StatusCodes.Status400BadRequest)
            .Produces<ApiErrorResult>(StatusCodes.Status401Unauthorized);
    }

    private static async Task<Results<Created<AuthenticatedResponse>, JsonHttpResult<ApiErrorResult>>> Endpoint(
        ICommandHandler<SignInWithPasskeyCommand, AuthenticatedResponse> handler,
        SessionCookieManager sessionCookieManager,
        SignInWithPasskeyRequest request,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(request, ct);

        return result.Match(
            () =>
            {
                var response = result.Value;
                sessionCookieManager.Set(response.SessionToken, response.SessionTokenExpiresAt);

                return TypedResults.Created((string?)null, response);
            },
            error => error.ToProblem());
    }
}
