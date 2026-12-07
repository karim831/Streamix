using Microsoft.Extensions.Options;

namespace Infrastructure.Cors;

internal sealed class AppCorsOptionsValidator : IValidateOptions<AppCorsOptions>
{
    public ValidateOptionsResult Validate(string? name, AppCorsOptions options)
    {
        var errors = options.GetErrors().ToArray();
        return errors.Length == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(errors);
    }
}