namespace Infrastructure.Options;

public class JwtOptions{
    public const string JwtSection = "JWT";

    public int LifeTimeInMinutes {get; set;}
    public required string ValidIssuer {get; set;}
    public required string ValidAudience {get; set;}
    public required string Key {get; set;}
}