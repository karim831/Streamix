using Application.Handlers.Auth.Passkeys.CreatePasskeyAssertionOptions;

namespace Presentation.Modules.Auth.Endpoints.Passkeys.CreatePasskeyAssertionOptions;

public sealed record CreatePasskeyAssertionOptionsRequest(string Email)
{
    public static implicit operator CreatePasskeyAssertionOptionsCommand(
        CreatePasskeyAssertionOptionsRequest request) =>
        new(request.Email);
}
