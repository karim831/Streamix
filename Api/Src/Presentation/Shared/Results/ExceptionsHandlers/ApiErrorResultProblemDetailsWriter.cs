using Presentation.Shared.Results.ErrorResults;

namespace Presentation.Shared.Results.ExceptionsHandlers;

internal sealed class ApiErrorResultProblemDetailsWriter : IProblemDetailsWriter
{
    public ValueTask WriteAsync(ProblemDetailsContext context)
    {
        var problem = context.ProblemDetails;
        var httpContext = context.HttpContext;

        var status = problem.Status ?? httpContext.Response.StatusCode;

        var result = new ApiErrorResult()
        {
            Title = problem.Title ?? "Error",
            Detail = problem.Detail ?? string.Empty,
            Status = status,
            Extensions = problem.Extensions.Count > 0
                ? new Dictionary<string, object?>(problem.Extensions)
                : null
        };

        httpContext.Response.StatusCode = status;
        return new ValueTask(httpContext.Response.WriteAsJsonAsync(result));
    }

    public bool CanWrite(ProblemDetailsContext context) => true;
}