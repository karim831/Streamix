using System.Text.Json;
using Application.Handlers.Auth.Passkeys.RegisterPasskey;

namespace Presentation.Modules.Auth.Endpoints.Passkeys.RegisterPasskey;

public sealed record RegisterPasskeyRequest(JsonElement Credential, string? Name)
{
    public static implicit operator RegisterPasskeyCommand(RegisterPasskeyRequest request) =>
        new RegisterPasskeyCommand(request.Credential.GetRawText(), request.Name);
}