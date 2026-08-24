using System.Reflection;
using Application.Shared.Contracts.Cqrs;
using Application.Shared.Decorators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public void AddApplicationServices()
        {
            var assemblies = new[]
            {
                AssemblyRef.Ref
            };
            
            services
                .AddCommandHandlers(assemblies)
                .AddValidation(assemblies);
        }

        private IServiceCollection AddCommandHandlers(Assembly[] assemblies)
        {
            services.Scan(scan =>
                scan.FromAssemblies(assemblies)
                    .AddClasses(c => c.AssignableTo(typeof(ICommandHandler<>)), publicOnly: false)
                    .AsImplementedInterfaces()
                    .WithScopedLifetime()

                    .AddClasses(c => c.AssignableTo(typeof(ICommandHandler<,>)), publicOnly: false)
                    .AsImplementedInterfaces()
                    .WithScopedLifetime());

            services.Decorate(typeof(ICommandHandler<>),
                typeof(ValidationDecorator.CommandHandler<>));
            
            services.Decorate(typeof(ICommandHandler<,>),
                typeof(ValidationDecorator.CommandHandler<,>));

            return services;
        }

        private IServiceCollection AddValidation(Assembly[] assemblies)
        {
            services.AddValidatorsFromAssemblies(
                assemblies,
                includeInternalTypes: true);

            return services;
        }
    }

}
