using Application.Handlers.Auth.PasswordlessOtp.Register;
using Application.Handlers.Auth.Shared.Responses;
using Application.Shared.Contracts.Handlers;
using Microsoft.AspNetCore.Http.HttpResults;
using Presentation.Shared.Cookies.Sessions;
using Presentation.Shared.Endpoints;
using Presentation.Shared.Results;
using Presentation.Shared.Results.ErrorResults;

namespace Presentation.Modules.Auth.Endpoints.PasswordlessOtp.Register;

internal sealed class RegisterEndpointMapper : IEndpointMapper<AuthEndpointGroupMapper>
{
    public void MapEndpoint(IEndpointRouteBuilder group)
        => group
            .MapPost("/register", Endpoint)
            .Produces<AuthenticatedResponse>(StatusCodes.Status201Created)
            .Produces<ApiErrorResult>(StatusCodes.Status400BadRequest);
    
    private static async Task<Results<Created<AuthenticatedResponse>, JsonHttpResult<ApiErrorResult>>> Endpoint(
        RegisterRequest request,
        ICommandHandler<RegisterCommand, AuthenticatedResponse> handler,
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