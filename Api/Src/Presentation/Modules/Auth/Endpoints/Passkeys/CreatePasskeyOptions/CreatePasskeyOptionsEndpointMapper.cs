using System.Net.Mime;
using Application.Handlers.Auth.Passkeys.CreatePasskeyOptions;
using Application.Shared.Contracts.Handlers;
using Microsoft.AspNetCore.Http.HttpResults;

using Presentation.Shared.Endpoints;
using Presentation.Shared.Results;
using Presentation.Shared.Results.ErrorResults;

namespace Presentation.Modules.Auth.Endpoints.Passkeys.CreatePasskeyOptions;

internal sealed class CreatePasskeyOptionsEndpointMapper : IEndpointMapper<AuthEndpointGroupMapper>
{
    public void MapEndpoint(IEndpointRouteBuilder parent)
    {
        parent.MapPost("/passkey/attestation-options", Endpoint)
            .RequireAuthorization()
            .Produces<CreatePasskeyOptionsResponse>(StatusCodes.Status201Created)
            .Produces<ApiErrorResult>(StatusCodes.Status401Unauthorized);
    }

    private async Task<Results<ContentHttpResult, JsonHttpResult<ApiErrorResult>>> Endpoint(
        ICommandHandler<CreatePasskeyOptionsCommand, string> handler,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(CreatePasskeyOptionsCommand.Instance, ct);

        return result.Match(
            () => TypedResults.Content(
                content: result.Value,
                contentType: MediaTypeNames.Application.Json,
                statusCode: StatusCodes.Status201Created),
            error => error.ToProblem());
    }
}