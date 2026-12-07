using Microsoft.Extensions.Options;

namespace Presentation.Shared.Cookies.Options;

internal sealed class BaseCookieOptionsValidator<TOptions>(IHostEnvironment environment)
    : IValidateOptions<TOptions> where TOptions : BaseCookieOptions
{
    public ValidateOptionsResult Validate(string? name, TOptions options)
    {
        var failures = new List<string>();

        if (options.SameSite == SameSiteMode.None && !options.Secure)
            failures.Add($"{typeof(TOptions).Name}: SameSite=None requires Secure=true.");

        if (environment.IsProduction() && !options.Secure)
            failures.Add($"{typeof(TOptions).Name}: Secure must be true in Production.");

        return failures.Count > 0
            ? ValidateOptionsResult.Fail(failures)
            : ValidateOptionsResult.Success;
    }
}