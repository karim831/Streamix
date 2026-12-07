using Application.Handlers.Auth.Shared.Describers;
using Application.Shared.Contracts.Authentication.Contexts;
using Application.Shared.Contracts.Authentication.Passkeys;
using Application.Shared.Contracts.Authentication.Users;
using Application.Shared.Contracts.Handlers;
using Application.Shared.Contracts.Persistence.UnitOfWork;
using Application.Shared.Options;
using Core.Entities.Identity;
using Core.Results;
using Microsoft.Extensions.Options;

namespace Application.Handlers.Auth.Passkeys.RegisterPasskey;

internal sealed class RegisterPasskeyCommandHandler(
    IUserManager userManager,
    IUserContext userContext,
    IPasskeyManager passkeyManager,
    IUnitOfWork unitOfWork,
    IOptions<PasskeyOptions> passkeyOptions) : ICommandHandler<RegisterPasskeyCommand>
{
    public async Task<Result> HandleAsync(RegisterPasskeyCommand command, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(userContext.UserId.ToString());

        if (user == null)
            return AuthenticationErrorDescriber.AuthenticatedUserNotFound;

        var passkeyCount = await userManager.GetPasskeyCountAsync(user);

        if (passkeyCount >= passkeyOptions.Value.MaxPasskeysPerUser)
            return AuthenticationErrorDescriber.PasskeyLimitReached;

        var passkeyName = command.Name?.Trim();
        
        var passkeyRegistrationResult = await passkeyManager.RegisterAsync(
            user,
            command.Credential,
            passkeyName,
            ct);

        if (passkeyRegistrationResult.IsFailure)
            return passkeyRegistrationResult;

        await unitOfWork.SaveChangesAsync(ct);

        return Result.Success();
    }
}
