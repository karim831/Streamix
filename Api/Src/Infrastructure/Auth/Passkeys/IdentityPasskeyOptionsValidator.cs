using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Infrastructure.Auth.Passkeys;

internal sealed class IdentityPasskeyOptionsValidator : IValidateOptions<IdentityPasskeyOptions>
{
    public ValidateOptionsResult Validate(string? name, IdentityPasskeyOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.ServerDomain))
            return ValidateOptionsResult.Fail(
                $"'{nameof(IdentityPasskeyOptions.ServerDomain)}' " +
                $"is required in the '{IdentityPasskeyOptions.SectionName}' configuration section.");
        
        if (options.AuthenticatorTimeout.TotalMinutes is < 1 or > 10)
            return ValidateOptionsResult.Fail(
                $"'{nameof(IdentityPasskeyOptions.AuthenticatorTimeout)}' " +
                $"must be between 1 and 10 minutes in the " +
                $"'{IdentityPasskeyOptions.SectionName}' configuration section.");

        return ValidateOptionsResult.Success;
    }
}
