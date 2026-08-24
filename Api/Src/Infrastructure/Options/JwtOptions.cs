namespace Infrastructure.Options;

public sealed class JwtOptions{
    public const string SectionName = "Jwt";

    public int LifeTimeInMinutes {get; init;}
    public required string ValidIssuer {get; init;}
    public required string ValidAudience {get; init;}
    public required string Key {get; init;}
}