using Application.Handlers.Auth.Passkeys.RegisterPasskey;
using Application.Shared.Contracts.Handlers;
using Microsoft.AspNetCore.Http.HttpResults;
using Presentation.Shared.Authorization.PasskeyChallenge;
using Presentation.Shared.Endpoints;
using Presentation.Shared.Results;
using Presentation.Shared.Results.ErrorResults;

namespace Presentation.Modules.Auth.Endpoints.Passkeys.RegisterPasskey;

internal sealed class RegisterPasskeyEndpointMapper : IEndpointMapper<AuthEndpointGroupMapper>
{
    public void MapEndpoint(IEndpointRouteBuilder parent)
    {
        parent.MapPost("/passkey/attestation", Endpoint)
            .RequireAuthorization(PasskeyChallengeRequirement.AttestationPolicy)
            .Produces(StatusCodes.Status201Created)
            .Produces<ApiErrorResult>(StatusCodes.Status401Unauthorized)
            .Produces<ApiErrorResult>(StatusCodes.Status400BadRequest);
    }

    private async Task<Results<Created, JsonHttpResult<ApiErrorResult>>> Endpoint(
        ICommandHandler<RegisterPasskeyCommand> handler,
        RegisterPasskeyRequest request,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(request, ct);

        return result.Match(
            TypedResults.Created,
            error => error.ToProblem());
    }
}