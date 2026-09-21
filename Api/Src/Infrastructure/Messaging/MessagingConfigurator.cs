using Application.Shared.Contracts.Configurators;
using Infrastructure.Persistence.PgSql.Contexts;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Messaging;

internal sealed class MessagingConfigurator : IConfigurator
{
    public void Configure(IServiceCollection services, IConfiguration configuration)
    {
        services.AddMassTransit((busConfigurator) =>
        {
            busConfigurator.AddConsumers(AssemblyRef.Ref, Application.AssemblyRef.Ref);
            busConfigurator.SetKebabCaseEndpointNameFormatter();
            
            busConfigurator.UsingRabbitMq((context, cfg) =>
            {
                var connectionString = configuration.GetConnectionString(MessageBroker.Name);
                cfg.Host(connectionString);
                cfg.ConfigureEndpoints(context);
            });
            
            busConfigurator.AddEntityFrameworkOutbox<AppDbContext>(efCfg =>
            {
                efCfg.UsePostgres();
                efCfg.UseBusOutbox();
            });
            
            busConfigurator.AddConfigureEndpointsCallback((context, _,
                cfg) =>
            {
                cfg.UseEntityFrameworkOutbox<AppDbContext>(context);
            });
            
        });

    }
}