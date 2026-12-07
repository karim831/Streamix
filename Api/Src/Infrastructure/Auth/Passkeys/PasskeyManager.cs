using Application.Handlers.Auth.Shared.Describers;
using Application.Shared.Contracts.Authentication.Passkeys;
using Application.Shared.Options;
using Core.Entities.Identity;
using Core.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Auth.Passkeys;

internal sealed partial class PasskeyManager(
    UserManager<User> userManager,
    SignInManager<User> signInManager,
    ILogger<PasskeyManager> logger) : IPasskeyManager
{
    public async Task<string> CreatePasskeyOptionsAsync(User user)
    {
        var options =  await signInManager.MakePasskeyCreationOptionsAsync(new PasskeyUserEntity()
        {
            Id = user.Id.ToString(),
            Name = user.Email!,
            DisplayName = user.FullName
        });

        return options;
    }

    public Task<string> CreatePasskeyAssertionOptionsAsync(User user) =>
        signInManager.MakePasskeyRequestOptionsAsync(user);

    public async Task<Result> RegisterAsync(
        User user,
        string credential,
        string? passkeyName,
        CancellationToken ct)
    {
        var attestationResult = await signInManager.PerformPasskeyAttestationAsync(credential);

        if (!attestationResult.Succeeded)
        {
            LogAttestationFailed(user.Id, attestationResult.Failure.Message);
            return AuthenticationErrorDescriber.PasskeyAttestationFailed;
        }

        attestationResult.Passkey.Name = passkeyName;
        
        await userManager.AddOrUpdatePasskeyAsync(user, attestationResult.Passkey);

        return Result.Success();
    }

    public async Task<Result<User>> AssertAsync(string credential, CancellationToken ct)
    {
        var assertionResult = await signInManager.PerformPasskeyAssertionAsync(credential);

        if (!assertionResult.Succeeded)
        {
            LogAssertionFailed(assertionResult.Failure.Message);
            return AuthenticationErrorDescriber.PasskeyAssertionFailed;
        }

        await userManager.AddOrUpdatePasskeyAsync(assertionResult.User, assertionResult.Passkey);

        return assertionResult.User;
    }
}
