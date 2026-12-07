using Microsoft.AspNetCore.OpenApi;

namespace Presentation.Shared.OpenApi;

public static class OpenApiExtensions
{
    public static OpenApiOptions AddSchemaTransformers(this OpenApiOptions options)
    {
        var transformerTypes = AssemblyRef.Ref
            .GetTypes()
            .Where(static type =>
                typeof(IOpenApiSchemaTransformer).IsAssignableFrom(type) &&
                type is { IsAbstract: false, IsInterface: false });

        foreach (var transformerType in transformerTypes)
        {
            var transformer = (IOpenApiSchemaTransformer)
                Activator.CreateInstance(transformerType)!;

            options.AddSchemaTransformer(transformer);
        }

        return options;
    }
}