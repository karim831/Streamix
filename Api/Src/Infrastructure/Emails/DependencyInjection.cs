using Application.Shared.Contracts.Emails;
using Infrastructure.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Emails;

internal static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddEmailServices(IConfiguration configuration)
        {
            services.Configure<SmtpOptions>(
                configuration.GetSection(SmtpOptions.SectionName));
            
            services.AddSingleton<SmtpClientService>();
            
            services.Scan(s =>
                s.FromAssemblies(AssemblyRef.Ref, Application.AssemblyRef.Ref)
                    .AddClasses(t => t.AssignableTo(typeof(IEmailSender<>)), false)
                    .AsImplementedInterfaces()
                    .WithScopedLifetime());
            
            return services;
        }
    }
}