using System.Text.Json.Nodes;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Presentation.Modules.Auth.Endpoints.Passkeys.SignInWithPasskey;

namespace Presentation.Shared.OpenApi.SchemaTransformers;

public sealed class SignInWithPasskeyRequestSchemaTransformer : IOpenApiSchemaTransformer
{
    public Task TransformAsync(
        OpenApiSchema schema,
        OpenApiSchemaTransformerContext context,
        CancellationToken cancellationToken)
    {
        if (context.JsonTypeInfo.Type != typeof(SignInWithPasskeyRequest))
            return Task.CompletedTask;

        var naming = context.JsonTypeInfo.Options.PropertyNamingPolicy;
        var credentialKey = Name(nameof(SignInWithPasskeyRequest.Credential));
        var rememberMeKey = Name(nameof(SignInWithPasskeyRequest.RememberMe));

        schema.Example = new JsonObject
        {
            [credentialKey] = new JsonObject
            {
                ["authenticatorAttachment"] = "platform",
                ["clientExtensionResults"] = new JsonObject(),
                ["id"] = "xQI6pJS7LXkWsjvwtvNao-qKONcOLB7NrgyAxMF2Pvk",
                ["rawId"] = "xQI6pJS7LXkWsjvwtvNao-qKONcOLB7NrgyAxMF2Pvk",
                ["response"] = new JsonObject
                {
                    ["authenticatorData"] = "SZYN5YgOjGh0NBcPZ5Q...=",
                    ["clientDataJSON"] = "eyJ0eXBlIjoid2ViYXV0aG4uZ2V0IiwiY2hhbGxlbmdlIjoi...",
                    ["signature"] = "MEUCIQDx...",
                    ["userHandle"] = (string?)null
                },
                ["type"] = "public-key"
            },
            [rememberMeKey] = false
        };

        if (schema.Properties?.TryGetValue(credentialKey, out var credentialSchema) == true
            && credentialSchema is OpenApiSchema credential)
        {
            credential.Type = JsonSchemaType.Object;
            credential.Description =
                "The PublicKeyCredential object exactly as returned by credential.toJSON() " +
                "after navigator.credentials.get().";
        }

        return Task.CompletedTask;

        string Name(string propertyName) =>
            naming?.ConvertName(propertyName) ?? propertyName;
    }
}
