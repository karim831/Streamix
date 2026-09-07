using Application.Messaging.Otps;
using Application.Shared.Contracts.Authentication.Otps;
using Application.Shared.Contracts.Handlers;
using Application.Shared.Contracts.Persistence.Otps;
using Application.Shared.Contracts.Persistence.UnitOfWork;
using Domain.Shared.Results;
using MassTransit;

namespace Application.Handlers.Auth.CreateOtp.CreateEmailOtp;

internal sealed class CreateEmailOtpCommandHandler(
    IOtpGenerator otpGenerator,
    IOtpHasher otpHasher,
    IOtpStore otpStore,
    IPublishEndpoint publishEndpoint,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateEmailOtpCommand>
{
    public async Task<Result> HandleAsync(CreateEmailOtpCommand command, CancellationToken ct)
    {
        var otpGenerated = otpGenerator.Generate();
        var codeHash = otpHasher.Hash(otpGenerated.Code);

        await using var transaction = await unitOfWork.BeginTransactionAsync(ct);
        
        await otpStore.StoreAsync(command.Email, codeHash, otpGenerated.ExpiresAt, otpGenerated.MaxAttempts, ct);

        await publishEndpoint.Publish(new EmailOtpCreated(command.Email, otpGenerated.Code), ct);

        await transaction.CommitAsync(ct);
        
        return Result.Success();
    }
}