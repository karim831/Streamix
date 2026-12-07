namespace Presentation.Shared.Results.ErrorResults;

public sealed record ApiErrorResult
{
    public string Title { get; init; } = string.Empty;
    public string Detail { get; init; } = string.Empty;
    public int Status { get; init; }
    public IReadOnlyDictionary<string, object?>? Extensions { get; init; }
}