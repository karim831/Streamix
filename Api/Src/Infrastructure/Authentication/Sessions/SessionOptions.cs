namespace Infrastructure.Authentication.Sessions;

public sealed class SessionOptions
{
    public const string SectionName = "Session";

    public int TokenSizeInBytes { get; init; }

    public int RememberMeDays { get; init; }

    public int DefaultDays { get; init; }

    public int GetExpirationDays(bool rememberMe)
        => rememberMe ? RememberMeDays : DefaultDays;
}