using Application.Handlers.Auth.Register;
using Application.Shared.Contracts.Handlers;
using Microsoft.Extensions.Options;
using Presentation.Configurations.Cookies;
using Presentation.Extensions;
using Presentation.Groups.Shared.Contracts.MapperContract;
using Presentation.Groups.Shared.Contracts.SwaggerContracts;

namespace Presentation.Groups.AuthGroup.Endpoints.RegisterEndpoint;

internal sealed class RegisterEndpointMapper : IEndpointMapper<AuthEndpointMapper>
{
    public void MapEndpoint(IEndpointRouteBuilder group)
        => group
            .MapPost("/register", Endpoint)
            .Produces<RegisterResponse>(StatusCodes.Status201Created)
            .Produces<ApiErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ApiErrorResponse>(StatusCodes.Status409Conflict);
    
    private static async Task<IResult> Endpoint(
        RegisterCommand command,
        ICommandHandler<RegisterCommand, RegisterResponse> handler,
        HttpContext httpContext,
        IOptions<SessionTokenCookieOptions> sessionTokenCookieOptions,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(command, ct);
        
        return result.Match(
            () => Results
                .Created(
                    (string?)null,
                    result.Value)
                .WithCookie(
                    httpContext,
                    SessionTokenCookieOptions.CookieKey,
                    result.Value.AuthenticationResponse.SessionToken,
                    sessionTokenCookieOptions.Value
                        .MapToCookieOptions(
                            result.Value.AuthenticationResponse.SessionTokenExpiresAt)),
            error => error.ToProblem());
    }
}