using Application.Shared.Contracts.Configurators;
using Asp.Versioning;

namespace Presentation.Shared.OpenApi;

internal sealed class OpenApiConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddApiVersioning(ops =>
            {
                ops.ApiVersionReader = new UrlSegmentApiVersionReader();
                ops.ReportApiVersions = true;
            })
            .AddApiExplorer(ops =>
            {
                ops.GroupNameFormat = "'v'VVV";
                ops.SubstituteApiVersionInUrl = true;
            })
            .AddOpenApi(ops =>
            {
                ops.Document
                    .AddDocumentTransformer((document, _, _) =>
                    {
                        document.Info.Title = "Streamix";

                        return Task.CompletedTask;
                    })
                    .AddSchemaTransformers();
            });
    }

}