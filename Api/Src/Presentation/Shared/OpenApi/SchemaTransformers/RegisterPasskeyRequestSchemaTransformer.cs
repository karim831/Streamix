using System.Text.Json.Nodes;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Presentation.Modules.Auth.Endpoints.Passkeys.RegisterPasskey;

namespace Presentation.Shared.OpenApi.SchemaTransformers;

public sealed class RegisterPasskeyRequestSchemaTransformer : IOpenApiSchemaTransformer
{
    public Task TransformAsync(
        OpenApiSchema schema,
        OpenApiSchemaTransformerContext context,
        CancellationToken cancellationToken)
    {
        if (context.JsonTypeInfo.Type != typeof(RegisterPasskeyRequest))
            return Task.CompletedTask;

        var naming = context.JsonTypeInfo.Options.PropertyNamingPolicy;

        var credentialKey = Name(nameof(RegisterPasskeyRequest.Credential));
        var nameKey = Name(nameof(RegisterPasskeyRequest.Name));

        schema.Example = new JsonObject
        {
            [credentialKey] = new JsonObject
            {
                ["authenticatorAttachment"] = "cross-platform",
                ["clientExtensionResults"] = new JsonObject(),
                ["id"] = "xQI6pJS7LXkWsjvwtvNao-qKONcOLB7NrgyAxMF2Pvk",
                ["rawId"] = "xQI6pJS7LXkWsjvwtvNao-qKONcOLB7NrgyAxMF2Pvk",
                ["response"] = new JsonObject
                {
                    ["attestationObject"] = "o2NmbXRkbm9uZWdhdHRTdG10oGhhdXRoRGF0YVik...",
                    ["authenticatorData"] = "0YsJBGKpfAdDXSMhe5EHwdtv4Qn5oXTceGdq5c6OO69F...",
                    ["clientDataJSON"] = "eyJ0eXBlIjoid2ViYXV0aG4uY3JlYXRlIiwiY2hhbGxlbmdlIjoi...",
                    ["publicKey"] = "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEiKNcKUnFuULs_ALCzzUS...",
                    ["publicKeyAlgorithm"] = -7,
                    ["transports"] = new JsonArray("usb")
                },
                ["type"] = "public-key"
            },
            [nameKey] = "My iPhone"
        };

        if (schema.Properties?.TryGetValue(credentialKey, out var credentialSchema) == true
            && credentialSchema is OpenApiSchema credential)
        {
            credential.Type = JsonSchemaType.Object;
            credential.Description =
                "The PublicKeyCredential object exactly as returned by credential.toJSON() " +
                "after navigator.credentials.create().";
        }

        return Task.CompletedTask;

        string Name(string propertyName) =>
            naming?.ConvertName(propertyName) ?? propertyName;
    }
}