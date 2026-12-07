using Application.Shared.Contracts.Configurators;
using Application.Shared.Contracts.Emails;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Emails;

internal sealed class EmailConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<SmtpOptions>()
            .BindConfiguration(SmtpOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();
        
        services.AddSingleton<SmtpClientService>();
            
        services.Scan(s =>
            s.FromAssemblies(AssemblyRef.Ref, Application.AssemblyRef.Ref)
                .AddClasses(t => t.AssignableTo(typeof(IEmailSender<>)), false)
                .AsImplementedInterfaces()
                .WithScopedLifetime());
    }
}