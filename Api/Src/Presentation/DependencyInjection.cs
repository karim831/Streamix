using System.Reflection;
using System.Text.Json.Serialization;
using Application.Shared.Contracts.Configurators;
using Asp.Versioning;
using Presentation.Shared.Results.ExceptionsHandlers;

namespace Presentation;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection ConfigureServices(IConfiguration configuration)
        {
            var assemblies = new[]
            {
                AssemblyRef.Ref,
                Infrastructure.AssemblyRef.Ref,
                Application.AssemblyRef.Ref
            };
            
            services
                .ConfigureSignalR()
                .ConfigureJsonSerialization()
                .ConfigureGlobalExceptions()
                .ApplyConfiguratorsFromAssemblies(configuration, assemblies);

            return services;
        }

        private IServiceCollection ConfigureGlobalExceptions()
        {
            services.Configure<RouteHandlerOptions>(o => o.ThrowOnBadRequest = true);
            
            services.AddSingleton<IProblemDetailsWriter, ApiErrorResultProblemDetailsWriter>(); // before AddProblemDetails
            services.AddProblemDetails();
            services.AddExceptionHandler<GlobalExceptionHandler>();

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

        private IServiceCollection ApplyConfiguratorsFromAssemblies(IConfiguration configuration, Assembly[] assemblies)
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
