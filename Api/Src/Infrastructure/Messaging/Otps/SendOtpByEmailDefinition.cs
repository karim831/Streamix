using Application.Messaging.Otps;
using Infrastructure.Emails.Exceptions;
using Infrastructure.Options.Messaging;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Messaging.Otps;

public class SendOtpByEmailDefinition : ConsumerDefinition<SendOtpByEmailConsumer>
{
        
    protected override void ConfigureConsumer(IReceiveEndpointConfigurator endpointConfigurator, IConsumerConfigurator<SendOtpByEmailConsumer> consumerConfigurator,
        IRegistrationContext context)
    {
        var configuration = context.GetRequiredService<IConfiguration>();

        var options = configuration
                          .GetSection(SendOtpByEmailOptions.SectionName)
                          .Get<SendOtpByEmailOptions>() 
                      ?? throw new InvalidOperationException(
                          $"Configuration section '{SendOtpByEmailOptions.SectionName}' is missing.");

        
        
        endpointConfigurator.DiscardFaultedMessages();
        
        endpointConfigurator.UseCircuitBreaker(cfg =>
        {
            cfg.TrackingPeriod = TimeSpan.FromMinutes(options.CircuitBreaker.TrackingPeriodInSeconds);
            cfg.ActiveThreshold = options.CircuitBreaker.ActiveThreshold;
            cfg.TripThreshold = options.CircuitBreaker.TripThreshold;
            cfg.ResetInterval = TimeSpan.FromMinutes(options.CircuitBreaker.ResetIntervalInSeconds);
        });

        endpointConfigurator.UseMessageRetry(r =>
        {
            r.Interval(options.IntervalRetry.RetryCount,
                TimeSpan.FromSeconds(options.IntervalRetry.RetryDelayInSeconds));
            
            r.Handle<TransientEmailException>();
        });


    }

    
}