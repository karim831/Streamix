using Application.Messaging.Otps;
using MassTransit;

namespace Infrastructure.Messaging.Consumers;

public class SendOtpByEmailConsumerDefinition : ConsumerDefinition<SendOtpByEmailConsumer>
{
    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<SendOtpByEmailConsumer> consumerConfigurator,
        IRegistrationContext context)
    {
        consumerConfigurator.Options<BatchOptions>(ops => ops
            .SetMessageLimit(ushort.MaxValue));
        
        endpointConfigurator.UseMessageRetry(r => r.None());
    }
}