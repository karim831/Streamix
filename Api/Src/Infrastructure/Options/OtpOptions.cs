namespace Infrastructure.Options;

public sealed class OtpOptions
{
    public const string SectionName = "Otp";

    public string Key { get; init; } = null!;
    public int Size { get; init; }
    public int MaxAttempts { get; init; }
    public int DurationInMin { get; init; }
}