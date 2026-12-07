using System.Text.Json.Nodes;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Presentation.Modules.Auth.Endpoints.PasswordlessOtp.EmailOtp;

namespace Presentation.Shared.OpenApi.SchemaTransformers;

public class CreateEmailOtpRequestSchemaTransformer : IOpenApiSchemaTransformer
{
    public Task TransformAsync(
        OpenApiSchema schema,
        OpenApiSchemaTransformerContext context,
        CancellationToken cancellationToken)
    {
        if (context.JsonTypeInfo.Type != typeof(CreateEmailOtpRequest)) return Task.CompletedTask;
        
        var naming = context.JsonTypeInfo.Options.PropertyNamingPolicy;

        schema.Example = new JsonObject()
        {
            [Name(nameof(CreateEmailOtpRequest.Email))] = "john.doe@example.com"
        };

        return Task.CompletedTask;

        string Name(string propertyName) =>
            naming?.ConvertName(propertyName) ?? propertyName;
    }
}