using Application.Shared.Contracts.Handlers;

namespace Application.Handlers.Auth.Passkeys.CreatePasskeyAssertionOptions;

public sealed record CreatePasskeyAssertionOptionsCommand(string Email) : Command;
