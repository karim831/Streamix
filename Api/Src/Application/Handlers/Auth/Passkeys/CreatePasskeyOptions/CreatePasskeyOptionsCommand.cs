using Application.Shared.Contracts.Handlers;

namespace Application.Handlers.Auth.Passkeys.CreatePasskeyOptions;

public sealed record CreatePasskeyOptionsCommand : Command
{
    public static readonly CreatePasskeyOptionsCommand Instance = new();
}