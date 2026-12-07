using System.Text.Json;
using Application.Shared.Contracts.Handlers;

namespace Application.Handlers.Auth.Passkeys.CreatePasskeyOptions;

public sealed record CreatePasskeyOptionsResponse 
{
    public required PasskeyRpEntity Rp { get; init; }
    public required PasskeyUserEntity User { get; init; }
    public required string Challenge { get; init; }
    public IReadOnlyList<PasskeyCredentialParameters> PubKeyCredParams { get; init; } = [];
    public ulong? Timeout { get; init; }
    public IReadOnlyList<PasskeyCredentialDescriptor> ExcludeCredentials { get; init; } = [];
    public PasskeyAuthenticatorSelection? AuthenticatorSelection { get; init; }
    public IReadOnlyList<string> Hints { get; init; } = [];
    public string? Attestation { get; init; }
    public IReadOnlyList<string> AttestationFormats { get; init; } = [];
    public JsonElement? Extensions { get; init; }
}

public sealed record PasskeyRpEntity(string Name, string? Id);

public sealed record PasskeyUserEntity(string Id, string Name, string DisplayName);

public sealed record PasskeyCredentialParameters(string Type, int Alg);

public sealed record PasskeyCredentialDescriptor(
    string Type,
    string Id,
    IReadOnlyList<string>? Transports);

public sealed record PasskeyAuthenticatorSelection(
    string? AuthenticatorAttachment,
    string? ResidentKey,
    bool? RequireResidentKey,
    string? UserVerification);