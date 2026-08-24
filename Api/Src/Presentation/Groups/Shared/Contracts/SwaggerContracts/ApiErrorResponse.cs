namespace Presentation.Groups.Shared.Contracts.SwaggerContracts;

public sealed record ApiErrorResponse
{
    public string Title { get; init; } = string.Empty;
    public string Detail { get; init; } = string.Empty;
    public int Status { get; init; }
    public Dictionary<string, object>? Extensions { get; init; }
}