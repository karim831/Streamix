using Application.Handlers.Auth.PasswordlessOtp.CreateOtp.CreateEmailOtp;
using Application.Shared.Contracts.Handlers;
using Asp.Versioning;
using Microsoft.AspNetCore.Http.HttpResults;
using Presentation.Shared.Endpoints;
using Presentation.Shared.Results;
using Presentation.Shared.Results.ErrorResults;

namespace Presentation.Modules.Auth.Endpoints.PasswordlessOtp.EmailOtp;

internal sealed class EmailOtpEndpointMapper : IEndpointMapper<AuthEndpointGroupMapper>
{
    public void MapEndpoint(IEndpointRouteBuilder group)
        => group.MapPost("/otp/email", Endpoint)
            .Produces(StatusCodes.Status201Created)
            .Produces<ApiErrorResult>(
                StatusCodes.Status400BadRequest,
                ProblemDetailsDefaults.MediaType.Json);
    
    private static async Task<Results<Created, JsonHttpResult<ApiErrorResult>>> Endpoint(
        CreateEmailOtpRequest request,
        ICommandHandler<CreateEmailOtpCommand> handler,
        CancellationToken ct)
    {
        var result = await handler.HandleAsync(request, ct);

        return result.Match(
            TypedResults.Created,
            error => error.ToProblem());
    }
}