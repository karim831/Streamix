using Application.Modules.Auth.CreateOtp;
using Application.Shared.Contracts.Cqrs;
using Presentation.Extensions;
using Presentation.Groups.Shared.Contracts;

namespace Presentation.Groups.AuthGroup.Endpoints;

internal sealed class OtpEndpointMapper : IEndpointMapper<AuthEndpointMapper>
{
    public void MapEndpoint(IEndpointRouteBuilder group) 
        => group.MapPost("/otp", Endpoint);
    
    private static async Task<IResult> Endpoint(
        CreateOtpCommand command,
        ICommandHandler<CreateOtpCommand> handler,
        CancellationToken ct)
    {
        var result = await handler.Handle(command, ct);

        return result.Match(
            () => Results.Created(string.Empty, null),
            error => error.ToProblem());
    }
}