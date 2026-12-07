using Application.Handlers.Auth.PasswordlessOtp.Login;
using Application.Handlers.Auth.Shared.Responses;
using Application.Shared.Contracts.Handlers;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Options;
using Presentation.Shared.Cookies;
using Presentation.Shared.Cookies.Sessions;
using Presentation.Shared.Endpoints;
using Presentation.Shared.Results;
using Presentation.Shared.Results.ErrorResults;

namespace Presentation.Modules.Auth.Endpoints.PasswordlessOtp.Login;

internal sealed class LoginEndpointMapper : IEndpointMapper<AuthEndpointGroupMapper>
{
    public void MapEndpoint(IEndpointRouteBuilder group)
        => group
            .MapPost("/login", Endpoint)
            .Produces<AuthenticatedResponse>(StatusCodes.Status201Created)
            .Produces<ApiErrorResult>(StatusCodes.Status400BadRequest)
            .Produces<ApiErrorResult>(StatusCodes.Status404NotFound);
    
    private static async Task<Results<Created<AuthenticatedResponse>, JsonHttpResult<ApiErrorResult>>> Endpoint(
        LoginRequest request,
        ICommandHandler<LoginCommand, AuthenticatedResponse> handler,
        SessionCookieManager sessionCookieManager,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(request, ct);
        
        return result.Match(
            () =>
            {
                var response = result.Value;
                sessionCookieManager.Set(response.SessionToken, response.SessionTokenExpiresAt);

                return TypedResults.Created((string?)null, result.Value);
            },
            error => error.ToProblem());
    }
}