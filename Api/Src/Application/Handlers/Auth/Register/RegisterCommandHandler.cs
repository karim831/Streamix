using Application.Shared.Contracts.Authentication.Jwt;
using Application.Shared.Contracts.Authentication.Otps;
using Application.Shared.Contracts.Authentication.Sessions;
using Application.Shared.Contracts.Handlers;
using Application.Shared.Contracts.Persistence.Otps;
using Application.Shared.Contracts.Persistence.Sessions;
using Application.Shared.Contracts.Persistence.UnitOfWork;
using Application.Shared.Extensions;
using Domain.Identity.Sessions;
using Domain.Identity.Users;
using Domain.Shared.Results;
using Microsoft.AspNetCore.Identity;

namespace Application.Handlers.Auth.Register;

internal sealed class RegisterCommandHandler(
    UserManager<User> userManager,
    IOtpStore otpStore,
    IOtpHasher otpHasher,
    ISessionTokenGenerator sessionTokenGenerator,
    ISessionTokenHasher sessionTokenHasher,
    ISessionStore sessionStore,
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
        
        var otpHash = await otpStore.ConsumeAsync(command.Email, ct);

        if (otpHash is null || !otpHasher.Verify(otpHash, command.OtpCode))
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
        
        var generatedSessionToken = sessionTokenGenerator.Generate(command.RememberMe);

        var session = new Session
        {
            Id = Guid.CreateVersion7(),
            SecretHash = sessionTokenHasher.Hash(generatedSessionToken.Secret),
            ExpiresAt = generatedSessionToken.ExpiresAt,
            User = user
        };

        sessionStore.Add(session);

        await transaction.CommitAsync(ct);

        var jwtToken = jwtTokenGenerator.GenerateToken(
            new JwtClaims(
                user.Id,
                session.Id,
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
                    generatedSessionToken.Secret,
                    command.RememberMe 
                        ? generatedSessionToken.ExpiresAt 
                        : null
                    )));
    }
}