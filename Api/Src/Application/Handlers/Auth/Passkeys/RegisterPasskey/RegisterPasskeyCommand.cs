using Application.Shared.Contracts.Handlers;

namespace Application.Handlers.Auth.Passkeys.RegisterPasskey;

public sealed record RegisterPasskeyCommand(string Credential, string? Name) : Command;