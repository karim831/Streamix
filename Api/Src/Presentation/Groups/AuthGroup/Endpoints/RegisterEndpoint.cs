using Application.Modules.Auth.Register;
using Application.Shared.Contracts.Cqrs;
using Presentation.Extensions;
using Presentation.Groups.Shared.Contracts;
using Presentation.Groups.Shared.Contracts.MapperContract;

namespace Presentation.Groups.AuthGroup.Endpoints;

internal sealed class RegisterEndpointMapper : IEndpointMapper<AuthEndpointMapper>
{
    public void MapEndpoint(IEndpointRouteBuilder group) 
        => group.MapPost("/register", Endpoint);
    
    private static async Task<IResult> Endpoint(
        RegisterCommand command,
        ICommandHandler<RegisterCommand> handler,
        CancellationToken ct)
    {
        var result = await handler.Handle(command, ct);
        
        return result.Match(
            () => Results.Created(string.Empty, null),
            error => error.ToProblem());
    }
}