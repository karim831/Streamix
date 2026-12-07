using Application.Handlers.Auth.Shared.Describers;
using Application.Shared.Contracts.Authentication.Passkeys;
using Application.Shared.Contracts.Authentication.Users;
using Application.Shared.Contracts.Handlers;
using Core.Results;

namespace Application.Handlers.Auth.Passkeys.CreatePasskeyAssertionOptions;

internal sealed class CreatePasskeyAssertionOptionsCommandHandler(
    IUserManager userManager,
    IPasskeyManager passkeyManager)
    : ICommandHandler<CreatePasskeyAssertionOptionsCommand, string>
{
    public async Task<Result<string>> HandleAsync(
        CreatePasskeyAssertionOptionsCommand command,
        CancellationToken ct)
    {
        var normalizedEmail = userManager.NormalizeEmail(command.Email);

        var user = await userManager.FindWithPasskeyByEmailAsync(normalizedEmail, ct);

        if (user is null)
            return AuthenticationErrorDescriber.PasskeyNotAvailable;

        return await passkeyManager.CreatePasskeyAssertionOptionsAsync(user);
    }
}
