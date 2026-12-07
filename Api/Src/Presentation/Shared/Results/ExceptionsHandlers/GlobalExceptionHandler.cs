using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Presentation.Shared.Results.ExceptionsHandlers;

internal sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken ct)
    {
        var problem = exception switch
        {
            BadHttpRequestException bad => MapBadRequest(bad),
            DbUpdateConcurrencyException concurrency => MapConcurrency(concurrency),
            _ => MapUnhandled(exception)
        };

        httpContext.Response.StatusCode = problem.Status!.Value;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception
        });
    }

    private ProblemDetails MapConcurrency(DbUpdateConcurrencyException ex)
    {
        logger.LogWarning(ex,
            "Concurrency conflict on {Entities}",
            string.Join(", ", ex.Entries.Select(e => e.Metadata.ClrType.Name)));

        return new ProblemDetails
        {
            Title = "Concurrency conflict",
            Detail = "The resource was modified by another request. Please reload and try again.",
            Status = StatusCodes.Status409Conflict,
            Extensions = { ["code"] = "CONCURRENCY_CONFLICT" }
        };
    }
    
    private static ProblemDetails MapBadRequest(BadHttpRequestException ex)
    {
        var problem = new ProblemDetails
        {
            Title = "Invalid request",
            Detail = "The request could not be read.",
            Status = ex.StatusCode
        };

        if (ex.InnerException is not JsonException { Path: { Length: > 0 } path } || path == "$") return problem;
        
        var field = path.StartsWith("$.") ? path[2..] : path;
        problem.Extensions["errors"] = new Dictionary<string, string[]>
        {
            [field] = ["The value has an invalid format."]
        };

        return problem;
    }

    private ProblemDetails MapUnhandled(Exception ex)
    {
        logger.LogError(ex, "Unhandled exception");

        return new ProblemDetails
        {
            Title = "Server error",
            Detail = "An unexpected error occurred.",
            Status = StatusCodes.Status500InternalServerError
        };
    }
}