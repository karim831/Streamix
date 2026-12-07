using System.Text.Json.Nodes;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Presentation.Modules.Auth.Endpoints.Passkeys.CreatePasskeyAssertionOptions;

namespace Presentation.Shared.OpenApi.SchemaTransformers;

internal sealed class CreatePasskeyAssertionOptionsRequestSchemaTransformer : IOpenApiSchemaTransformer
{
    public Task TransformAsync(
        OpenApiSchema schema,
        OpenApiSchemaTransformerContext context,
        CancellationToken cancellationToken)
    {
        if (context.JsonTypeInfo.Type != typeof(CreatePasskeyAssertionOptionsRequest))
        {
            return Task.CompletedTask;
        }

        schema.Description = "Request to start a passkey authentication ceremony for the given account.";

        if (schema.Properties is not null &&
            schema.Properties.TryGetValue("email", out var emailProperty) &&
            emailProperty is OpenApiSchema email)
        {
            email.Type = JsonSchemaType.String;
            email.Format = "email";
            email.Description = "Email address of the account to authenticate.";
            email.Example = JsonValue.Create("john.doe@example.com");
        }

        schema.Required ??= new HashSet<string>();
        schema.Required.Add("email");

        schema.Example = new JsonObject
        {
            ["email"] = "john.doe@example.com"
        };

        return Task.CompletedTask;
    }
}