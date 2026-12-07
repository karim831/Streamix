using System.Text.Json;

namespace Presentation.Shared.Results.ErrorResults;

internal static class ApiErrorResultWriter
{
    public static async Task WriteAsync(
        HttpContext context,
        int status,
        string title,
        string detail)
    {
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json";

        var response = new ApiErrorResult
        {
            Title = title,
            Detail = detail,
            Status = status
        };

        await JsonSerializer.SerializeAsync(
            context.Response.Body,
            response);
    }
}
