using Application.Handlers.Auth.Shared.Describers;
using Application.Shared.Contracts.Authentication.Contexts;
using Application.Shared.Contracts.Authentication.Passkeys;
using Application.Shared.Contracts.Authentication.Users;
using Application.Shared.Contracts.Handlers;
using Core.Results;

namespace Application.Handlers.Auth.Passkeys.CreatePasskeyOptions;

internal sealed class CreatePasskeyOptionsCommandHandler(
    IUserManager userManager,
    IUserContext userContext,
    IPasskeyManager passkeyManager) :
    ICommandHandler<CreatePasskeyOptionsCommand, string>
{
    public async Task<Result<string>> HandleAsync(CreatePasskeyOptionsCommand command, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(userContext.UserId.ToString());

        if (user == null)
            return AuthenticationErrorDescriber.AuthenticatedUserNotFound;

        return await passkeyManager.CreatePasskeyOptionsAsync(user);
    }
}
