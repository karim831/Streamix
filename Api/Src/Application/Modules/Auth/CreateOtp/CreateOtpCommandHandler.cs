using Application.Shared.Contracts.Authentication.Otps;
using Application.Shared.Contracts.Cqrs;
using Application.Shared.Contracts.Persistence.Otps;
using Domain.Shared.Results;
using MassTransit;
using Microsoft.Extensions.Options;

namespace Application.Modules.Auth.CreateOtp;

internal sealed class OtpCommandHandler(
    IOtpGenerator otpGenerator,
    IOtpHasher otpHasher,
    IOtpRepository otpRepository,
    ISendEndpointProvider sendEndpointProvider) : ICommandHandler<CreateOtpCommand>
{
    public async Task<Result> Handle(CreateOtpCommand command, CancellationToken ct)
    {
        var code = otpGenerator.Generate();
        var codeHash = otpHasher.Hash(code);
        
        await otpRepository.StoreAsync(command.Email, codeHash, ct);
        
        return Result.Success();
    }
}