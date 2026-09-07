using Application.Handlers.Auth.CreateOtp.CreateEmailOtp;
using Application.Shared.Contracts.Handlers;
using Asp.Versioning;
using Presentation.Extensions;
using Presentation.Groups.Shared.Contracts.MapperContract;
using Presentation.Groups.Shared.Contracts.SwaggerContracts;

namespace Presentation.Groups.AuthGroup.Endpoints;

internal sealed class EmailOtpEndpointMapper : IEndpointMapper<AuthEndpointMapper>
{
    public void MapEndpoint(IEndpointRouteBuilder group)
        => group.MapPost("/otp/email", Endpoint)
            .Produces(StatusCodes.Status201Created)
            .Produces<ApiErrorResponse>(
                StatusCodes.Status400BadRequest,
                ProblemDetailsDefaults.MediaType.Json);
    
    private static async Task<IResult> Endpoint(
        CreateEmailOtpCommand command,
        ICommandHandler<CreateEmailOtpCommand> handler,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(command, ct);

        return result.Match(
            () => Results.Created(string.Empty, null),
            error => error.ToProblem());
    }
}