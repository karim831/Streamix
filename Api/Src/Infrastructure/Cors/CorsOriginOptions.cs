namespace Infrastructure.Cors;

public sealed class CorsOriginOptions
{
    public string Origin { get; set; } = null!;
    public string[] Methods { get; set; } = [];
    public string[] Headers { get; set; } = [];
    public string[] ExposedHeaders { get; set; } = [];
    public bool AllowCredentials { get; set; }
    public bool AllowPasskeys { get; set; }

    internal ParsedOrigin? Parsed =>
        field ??= ParsedOrigin.TryParse(Origin, out var p) ? p : null;
}
