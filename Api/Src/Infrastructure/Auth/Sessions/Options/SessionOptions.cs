using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Auth.Sessions.Options;

public sealed record SessionOptions
{
    public const string SectionName = "Session";
    
    [Range(16, 128)]
    public int TokenSizeInBytes { get; init; }

    [Range(1, 365)]
    public int RememberMeDays { get; init; }

    [Range(1, 365)]
    public int DefaultDays { get; init; }

    public int GetExpirationDays(bool rememberMe)
        => rememberMe ? RememberMeDays : DefaultDays;
}