using Application.Shared.Contracts.Emails;
using Application.Shared.Contracts.Persistence.Otps;
using MassTransit;

namespace Application.Messaging.Otps;

public class SendOtpByEmailConsumer(
    IOtpRepository otpRepository) : IConsumer<Batch<OtpCreated>>
{
    public async Task Consume(ConsumeContext<Batch<OtpCreated>> context)
    {
        var taskList = new List<Task>();
        foreach (var otpCreated in context.Message)
        {
            var otp = await otpRepository.GetAsync(otpCreated.Message.Email, context.CancellationToken);

            if (otp is null)
                return;
            
            taskList.Add(File.AppendAllTextAsync("test.mail", otp));
        }

        Task.WaitAll(taskList);
    }
}