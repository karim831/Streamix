using System.ComponentModel.DataAnnotations;

namespace Infrastructure.Auth.Otps;

public sealed record OtpOptions
{
    public const string SectionName = "Otp";

    [Range(4, 8)]
    public int Size { get; init; }
    [Range(3, 5)]
    public int MaxAttempts { get; init; }
    [Range(5, 15)]
    public int DurationInMin { get; init; }
}