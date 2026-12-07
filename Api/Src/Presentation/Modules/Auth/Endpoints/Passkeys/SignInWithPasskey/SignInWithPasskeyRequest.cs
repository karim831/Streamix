using System.Text.Json;
using Application.Handlers.Auth.Passkeys.SignInWithPasskey;

namespace Presentation.Modules.Auth.Endpoints.Passkeys.SignInWithPasskey;

public sealed record SignInWithPasskeyRequest(JsonElement Credential, bool RememberMe)
{
    public static implicit operator SignInWithPasskeyCommand(SignInWithPasskeyRequest request) =>
        new(request.Credential.GetRawText(), request.RememberMe);
}
