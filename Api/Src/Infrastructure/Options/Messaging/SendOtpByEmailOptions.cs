namespace Infrastructure.Options.Messaging;

public sealed class SendOtpByEmailOptions
{
    public const string SectionName = "Messaging:SendOtpByEmail";

    public IntervalRetryOptions IntervalRetry { get; init; } = null!;
    public CircuitBreakerOptions CircuitBreaker { get; init; } = null!;
}

public sealed class IntervalRetryOptions
{
    public int RetryCount { get; init; }
    public int RetryDelayInSeconds { get; init; }
}

public sealed class CircuitBreakerOptions
{
    public int TrackingPeriodInSeconds { get; init; }
    public int ActiveThreshold { get; init; }
    public int TripThreshold { get; init; }
    public int ResetIntervalInSeconds { get; init; }
}
