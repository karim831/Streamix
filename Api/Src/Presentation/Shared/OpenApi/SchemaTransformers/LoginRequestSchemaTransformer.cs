using System.Text.Json.Nodes;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Presentation.Modules.Auth.Endpoints.PasswordlessOtp.Login;

namespace Presentation.Shared.OpenApi.SchemaTransformers;

public class LoginRequestSchemaTransformer : IOpenApiSchemaTransformer
{
    public Task TransformAsync(
        OpenApiSchema schema,
        OpenApiSchemaTransformerContext context,
        CancellationToken cancellationToken)
    {
        if (context.JsonTypeInfo.Type != typeof(LoginRequest)) return Task.CompletedTask;
        
        var naming = context.JsonTypeInfo.Options.PropertyNamingPolicy;

        schema.Example = new JsonObject
        {
            [Name(nameof(LoginRequest.Email))] = "john.doe@example.com",
            [Name(nameof(LoginRequest.OtpCode))] = "",
            [Name(nameof(LoginRequest.RememberMe))] = true
        };

        return Task.CompletedTask;

        string Name(string propertyName) =>
            naming?.ConvertName(propertyName) ?? propertyName;
    }
}