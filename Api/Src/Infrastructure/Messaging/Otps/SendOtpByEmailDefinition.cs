using Application.Messaging.Otps;
using Infrastructure.Emails.Exceptions;
using MassTransit;

namespace Infrastructure.Messaging.Otps;

public class SendOtpByEmailDefinition : ConsumerDefinition<SendOtpByEmailConsumer>
{
    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<SendOtpByEmailConsumer> consumerConfigurator,
        IRegistrationContext context)
    {
        endpointConfigurator.DiscardFaultedMessages();

        endpointConfigurator.UseCircuitBreaker(cfg =>
        {
            cfg.TrackingPeriod = TimeSpan.FromSeconds(60);
            cfg.ActiveThreshold = 50;
            cfg.TripThreshold = 50;
            cfg.ResetInterval = TimeSpan.FromSeconds(60);
        });

        endpointConfigurator.UseMessageRetry(r =>
        {
            r.Interval(3, TimeSpan.FromSeconds(2));

            r.Handle<TransientEmailException>();
        });
    }
}