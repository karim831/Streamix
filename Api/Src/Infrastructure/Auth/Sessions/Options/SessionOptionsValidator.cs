using Microsoft.Extensions.Options;

namespace Infrastructure.Auth.Sessions.Options;

public class SessionOptionsValidator : IValidateOptions<SessionOptions>
{
    public ValidateOptionsResult Validate(string? name, SessionOptions options) => 
        options.RememberMeDays < options.DefaultDays
            ? ValidateOptionsResult.Fail(
                $"Session:RememberMeDays ({options.RememberMeDays}) must be greater than or equal to " +
                $"Session:DefaultDays ({options.DefaultDays}).")
            : ValidateOptionsResult.Success;
}