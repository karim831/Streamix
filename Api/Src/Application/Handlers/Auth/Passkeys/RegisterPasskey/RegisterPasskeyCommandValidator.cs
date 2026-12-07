using Application.Shared.Options;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace Application.Handlers.Auth.Passkeys.RegisterPasskey;

internal sealed class RegisterPasskeyCommandValidator : AbstractValidator<RegisterPasskeyCommand>
{
    public RegisterPasskeyCommandValidator(IOptions<PasskeyOptions> passkeyOptions)
    {
        var maxNameLength = passkeyOptions.Value.MaxPasskeyNameLength;

        RuleFor(c => c.Credential)
            .NotEmpty();

        RuleFor(c => c.Name)
            .Must(name => name is null || !string.IsNullOrWhiteSpace(name))
            .WithMessage("Passkey name cannot be empty or whitespace.")
            .Must(name => name is null || name.Trim().Length <= maxNameLength)
            .WithMessage($"Passkey name cannot exceed {maxNameLength} characters.");
    }
}
