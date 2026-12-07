using System.Text.Json.Nodes;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Presentation.Modules.Auth.Endpoints.PasswordlessOtp.Register;

namespace Presentation.Shared.OpenApi.SchemaTransformers;

internal sealed class RegisterRequestSchemaTransformer : IOpenApiSchemaTransformer
{
    public Task TransformAsync(
        OpenApiSchema schema,
        OpenApiSchemaTransformerContext context,
        CancellationToken cancellationToken)
    {
        if (context.JsonTypeInfo.Type != typeof(RegisterRequest)) return Task.CompletedTask;
        
        var naming = context.JsonTypeInfo.Options.PropertyNamingPolicy;

        schema.Example = new JsonObject()
        {
            [Name(nameof(RegisterRequest.FirstName))] = "John",
            [Name(nameof(RegisterRequest.LastName))] = "Doe",
            [Name(nameof(RegisterRequest.Email))] = "john.doe@example.com",
            [Name(nameof(RegisterRequest.OtpCode))] = "",
            [Name(nameof(RegisterRequest.RememberMe))] = true
        };

        return Task.CompletedTask;

        string Name(string propertyName) =>
            naming?.ConvertName(propertyName) ?? propertyName;
    }
}