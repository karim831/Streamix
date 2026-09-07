using Application.Shared.Contracts.Configurators;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Shared.Configurators;

internal sealed class ValidationConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddValidatorsFromAssemblies([AssemblyRef.Ref], includeInternalTypes: true);
        
        // services.Decorate(typeof(ICommandHandler<>),
        //     typeof(ValidationDecorator.CommandHandler<>));
        //     
        // services.Decorate(typeof(ICommandHandler<,>),
        //     typeof(ValidationDecorator.CommandHandler<,>));
    }
}