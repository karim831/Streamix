namespace Infrastructure.Authentication.Otps;

public sealed class OtpOptions
{
    public const string SectionName = "Otp";

    public int Size { get; init; }
    public int MaxAttempts { get; init; }
    public int DurationInMin { get; init; }
}