using Application.Handlers.Auth.Register;
using Application.Shared.Contracts.Configurators;
using Application.Shared.Contracts.Decorations;
using Application.Shared.Contracts.Handlers;
using Application.Shared.Decorators.Validations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Shared.Configurators;

internal sealed class HandlerDecorationConfigurator : IConfigurator
{
    private static readonly Type[] HandlerInterfaceDefinitions =
    [
        typeof(ICommandHandler<>),
        typeof(ICommandHandler<,>)
    ];
    
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        var decorations = AssemblyRef.Ref
            .GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false })
            .Where(t => typeof(IHandlerDecoration).IsAssignableFrom(t))
            .Select(t => (IHandlerDecoration)Activator.CreateInstance(t)!);


        foreach (var decoration in decorations)
            ApplyDecoration(services, decoration);
        
        ApplyGlobalDecoration(services);
    }

    private static void ApplyGlobalDecoration(IServiceCollection services)
    {
        services.Decorate(typeof(ICommandHandler<>), typeof(ValidationDecorator.CommandHandler<>));
        services.Decorate(typeof(ICommandHandler<,>), typeof(ValidationDecorator.CommandHandler<,>));
    }

    private static void ApplyDecoration(IServiceCollection services, IHandlerDecoration decoration)
    {
        if (decoration.Decorators.Length == 0)
            return;

        var implementedHandlerInterfaces = decoration.HandlerType
            .GetInterfaces()
            .Where(i => i.IsGenericType && HandlerInterfaceDefinitions.Contains(i.GetGenericTypeDefinition()));

        foreach (var handlerInterface in implementedHandlerInterfaces)
        {
            var genericArguments = handlerInterface.GetGenericArguments();
            
            foreach (var openDecoratorType in decoration.Decorators.Reverse())
            {
                if (openDecoratorType.GetGenericArguments().Length != genericArguments.Length)
                    
                    throw new InvalidOperationException(
                        $"Decorator '{openDecoratorType.FullName}' cannot be applied to '{decoration.HandlerType.FullName}': " +
                        $"expected {genericArguments.Length} generic argument(s) to match '{handlerInterface.FullName}', " +
                        $"but the decorator declares {openDecoratorType.GetGenericArguments().Length}.");

                var closedDecoratedType = openDecoratorType.MakeGenericType(genericArguments);

                services.Decorate(handlerInterface, closedDecoratedType);
            }
        }
    }
}