using Application.Shared.Contracts.Emails;
using Application.Shared.Contracts.Emails.Otps;
using Application.Shared.Contracts.Persistence.Otps;
using MassTransit;

namespace Application.Messaging.Otps;

public class SendOtpByEmailConsumer(
    IOtpRepository otpRepository,
    IEmailSender<SendEmailOtpModel> sender) : IConsumer<EmailOtpCreated>
{
    private const string Subject = "verification code";
    
    public async Task Consume(ConsumeContext<EmailOtpCreated> context)
    {
        var model = new SendEmailOtpModel(
            Subject,
            context.Message.Email, 
            context.Message.Code);

        await sender.SendAsync(model, context.CancellationToken);
    }
}