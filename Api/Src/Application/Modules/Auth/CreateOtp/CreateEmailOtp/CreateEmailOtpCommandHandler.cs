using Application.Messaging.Otps;
using Application.Shared.Contracts.Authentication.Otps;
using Application.Shared.Contracts.Cqrs;
using Application.Shared.Contracts.Persistence;
using Application.Shared.Contracts.Persistence.Otps;
using Domain.Shared.Results;
using MassTransit;

namespace Application.Modules.Auth.CreateOtp.CreateEmailOtp;

internal sealed class CreateEmailOtpCommandHandler(
    IOtpGenerator otpGenerator,
    IOtpHasher otpHasher,
    IOtpRepository otpRepository,
    IPublishEndpoint publishEndpoint,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateEmailOtpCommand>
{
    public async Task<Result> Handle(CreateEmailOtpCommand command, CancellationToken ct)
    {
        var code = otpGenerator.Generate();
        var codeHash = otpHasher.Hash(code);

        await unitOfWork.BeginTransactionAsync(ct);
        
        await otpRepository.StoreAsync(command.Email, codeHash, ct);

        await publishEndpoint.Publish(new EmailOtpCreated(command.Email, code), ct);

        await unitOfWork.CommitTransactionAsync(ct);
        
        return Result.Success();
    }
}