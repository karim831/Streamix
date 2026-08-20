using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Emails;

internal static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddEmailServices(IConfiguration configuration)
        {
            var smtp = configuration.GetSection(SmtpOptions.SmtpSection).Get<SmtpOptions>()
                       ?? throw new InvalidOperationException("Smtp configuration is invalid");

            services
                .AddFluentEmail(smtp.EmailSender, smtp.SenderName)
                .AddRazorRenderer()
                .AddSmtpSender(smtp.Host, smtp.Port, smtp.UserName, smtp.Password);
            
            return services;
            
        }
    }
}