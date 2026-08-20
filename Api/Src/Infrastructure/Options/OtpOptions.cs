namespace Infrastructure.Options;

public record OtpOptions(
    string Key, 
    int Size,
    int MaxAttempts, 
    int DurationInMin)
{
    public const string OtpSection = "Otp";
}