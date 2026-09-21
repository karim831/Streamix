using System.Reflection;
using System.Text.Json.Serialization;
using Application.Shared.Contracts.Configurators;
using Asp.Versioning;
namespace Presentation;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection ConfigureServices(IConfiguration configuration)
        {
            services
                .AddCorsPolicy()
                .ConfigureOpenApi()
                .ConfigureSignalR()
                .ConfigureJsonSerialization()
                .ConfigureApiVersioning()
                .ApplyConfiguratorsFromAssemblies(
                    configuration,
                    AssemblyRef.Ref,
                    Infrastructure.AssemblyRef.Ref,
                    Application.AssemblyRef.Ref);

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

        private IServiceCollection ConfigureOpenApi()
        {
            services.AddOpenApi(ops =>
            {
                ops.AddDocumentTransformer((document, _, _) =>
                {
                    document.Info.Title = "Streamix | v1";

                    return Task.CompletedTask;
                });
            });

            return services;
        }
        
        private IServiceCollection ConfigureSignalR()
        {
            services.AddSignalR();
            return services;
        }

        private IServiceCollection ConfigureJsonSerialization()
        {
            services.ConfigureHttpJsonOptions(options =>
            {
                options.SerializerOptions.DefaultIgnoreCondition =
                    JsonIgnoreCondition.WhenWritingNull;
            });

            return services;
        }

        private IServiceCollection ConfigureApiVersioning()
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

        private IServiceCollection ApplyConfiguratorsFromAssemblies(
            IConfiguration configuration,
            params Assembly[] assemblies)
        {
            var types = assemblies
                .SelectMany(assembly => assembly.GetTypes())
                .Where(t =>
                    typeof(IConfigurator).IsAssignableFrom(t) &&
                    t is { IsAbstract: false, IsInterface: false });

            foreach (var type in types)
            {
                var configurator = (IConfigurator)(
                    Activator.CreateInstance(type)
                    ?? throw new InvalidOperationException(
                        $"Could not create configuration '{type.FullName}'."));

                configurator.Configure(services, configuration);
            }

            return services;
        }
    }
}