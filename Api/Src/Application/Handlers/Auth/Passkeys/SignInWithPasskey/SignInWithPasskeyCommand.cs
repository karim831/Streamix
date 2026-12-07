using Application.Shared.Contracts.Handlers;

namespace Application.Handlers.Auth.Passkeys.SignInWithPasskey;

public sealed record SignInWithPasskeyCommand(string Credential, bool RememberMe) : Command;
