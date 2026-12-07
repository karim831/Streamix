using System.Net.Mime;
using Application.Handlers.Auth.Passkeys.CreatePasskeyAssertionOptions;
using Application.Shared.Contracts.Handlers;
using Microsoft.AspNetCore.Http.HttpResults;
using Presentation.Shared.Endpoints;
using Presentation.Shared.Results;
using Presentation.Shared.Results.ErrorResults;

namespace Presentation.Modules.Auth.Endpoints.Passkeys.CreatePasskeyAssertionOptions;

internal sealed class CreatePasskeyAssertionOptionsEndpointMapper : IEndpointMapper<AuthEndpointGroupMapper>
{
    public void MapEndpoint(IEndpointRouteBuilder parent)
    {
        parent.MapPost("/passkey/assertion-options", Endpoint)
            .Produces(StatusCodes.Status200OK, contentType: MediaTypeNames.Application.Json)
            .Produces<ApiErrorResult>(StatusCodes.Status404NotFound);
    }

    private async Task<Results<ContentHttpResult, JsonHttpResult<ApiErrorResult>>> Endpoint(
        ICommandHandler<CreatePasskeyAssertionOptionsCommand, string> handler,
        CreatePasskeyAssertionOptionsRequest request,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(request, ct);

        return result.Match(
            () => TypedResults.Content(
                content: result.Value,
                contentType: MediaTypeNames.Application.Json,
                statusCode: StatusCodes.Status200OK),
            error => error.ToProblem());
    }
}
