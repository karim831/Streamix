using Application.Shared.Contracts.Authentication.Jwt;
using Application.Shared.Contracts.Authentication.Otps;
using Application.Shared.Contracts.Authentication.Sessions;
using Application.Shared.Contracts.Handlers;
using Application.Shared.Contracts.Persistence.UnitOfWork;
using Application.Shared.Extensions;
using Domain.Identity.Users;
using Domain.Shared.Results;
using Microsoft.AspNetCore.Identity;

namespace Application.Handlers.Auth.Register;

internal sealed class RegisterCommandHandler(
    UserManager<User> userManager,
    IOtpManager otpManager,
    ISessionManager sessionManager,
    IJwtTokenGenerator jwtTokenGenerator,
    IUnitOfWork unitOfWork)
    : ICommandHandler<RegisterCommand, RegisterResponse>
{
    public async Task<Result<RegisterResponse>> HandleAsync(
        RegisterCommand command,
        CancellationToken ct)
    {
        var exists = await userManager.ExistsByEmailAsync(command.Email, ct);
        if (exists)
            return UserErrorDescriber.EmailAlreadyExists;

        if(!await otpManager.VerifyAsync(command.Email, command.OtpCode, ct))
            return UserErrorDescriber.OtpIsInvalid;
            
        var user = new User
        {
            Id = Guid.CreateVersion7(),
            Email = command.Email,
            FirstName = command.FirstName,
            LastName = command.LasName
        };
        
        await using var transaction = await unitOfWork.BeginTransactionAsync(ct);
        
        await userManager.CreateAsync(user, command.Password);
        
        var createdSession = sessionManager.Create(user, command.RememberMe);

        await transaction.CommitAsync(ct);

        var jwtToken = jwtTokenGenerator.GenerateToken(
            new JwtClaims(
                user.Id,
                createdSession.Session.Id,
                user.Email!,
                user.SecurityStamp!));

        return Result<RegisterResponse>.Success(
            new RegisterResponse(
                user.FirstName,
                user.LastName,
                user.Email!,
                new AuthenticationResponse(
                    jwtToken.Value,
                    jwtToken.ExpiresAt,
                    createdSession.Token,
                    command.RememberMe 
                        ? createdSession.Session.ExpiresAt 
                        : null
                    )));
    }
}