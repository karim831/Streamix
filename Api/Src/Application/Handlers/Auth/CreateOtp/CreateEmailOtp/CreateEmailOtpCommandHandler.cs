using Application.Messaging.Otps;
using Application.Shared.Contracts.Authentication.Otps;
using Application.Shared.Contracts.Handlers;
using Application.Shared.Contracts.Persistence.UnitOfWork;
using Domain.Shared.Results;
using MassTransit;

namespace Application.Handlers.Auth.CreateOtp.CreateEmailOtp;

internal sealed class CreateEmailOtpCommandHandler(
    IOtpManager otpManager,
    IPublishEndpoint publishEndpoint,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateEmailOtpCommand>
{
    public async Task<Result> HandleAsync(CreateEmailOtpCommand command, CancellationToken ct)
    {
        var code = await otpManager.CreateAsync(command.Email, ct);
        
        await publishEndpoint.Publish(new EmailOtpCreated(command.Email, code), ct);
        await unitOfWork.SaveChangesAsync(ct);
        
        return Result.Success();
    }
}