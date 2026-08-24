using System.Text.Json.Serialization;
using Asp.Versioning;

namespace Presentation;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddPresentationServices(IConfiguration configuration)
        {
            services
                .AddCorsPolicy()
                .AddOpenApi()
                .AddSignalRSupport()
                .AddJsonOptions()
                .AddApiVersioning();

            return services;
        }

        private IServiceCollection AddCorsPolicy()
        {
            // services.AddCors(options =>
            // {
            //     options.AddDefaultPolicy((policy) =>
            //     {
            //         var provider = services.BuildServiceProvider();
            //         
            //         var clientAppOptions = provider.GetRequiredService<IOptions<ClientAppOptions>>().Value;
            //         
            //         policy
            //             .WithOrigins(clientAppOptions.BaseUrl)
            //             .AllowAnyHeader()
            //             .AllowAnyMethod()
            //             .AllowCredentials();
            //     });
            // });
            //
            return services;
        }

        private IServiceCollection AddSignalRSupport()
        {
            services.AddSignalR();
            return services;
        }

        private IServiceCollection AddJsonOptions()
        {
            services.ConfigureHttpJsonOptions(options =>
            {
                options.SerializerOptions.DefaultIgnoreCondition =
                    JsonIgnoreCondition.WhenWritingNull;
            });

            return services;
        }

        private IServiceCollection AddApiVersioning()
        {
            services.AddApiVersioning(ops =>
            {
                ops.ApiVersionReader = new UrlSegmentApiVersionReader();
                ops.ReportApiVersions = true;
            }).AddApiExplorer(ops =>
            {
                ops.GroupNameFormat = "'v'VVV";
                ops.SubstituteApiVersionInUrl = true;
            });

            return services;
        }
    }
}
