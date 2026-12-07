using Application.Handlers.Auth.Shared.Describers;
using Application.Handlers.Auth.Shared.Responses;
using Application.Shared.Contracts.Authentication.Jwt;
using Application.Shared.Contracts.Authentication.Otps;
using Application.Shared.Contracts.Authentication.Sessions;
using Application.Shared.Contracts.Authentication.Users;
using Application.Shared.Contracts.Handlers;
using Application.Shared.Contracts.Persistence.UnitOfWork;
using Core.Entities.Identity;
using Core.Results;

namespace Application.Handlers.Auth.PasswordlessOtp.Register;

internal sealed class RegisterCommandHandler(
    IUserManager userManager,
    IOtpManager otpManager,
    ISessionManager sessionManager,
    IJwtTokenGenerator jwtTokenGenerator,
    IUnitOfWork unitOfWork)
    : ICommandHandler<RegisterCommand, AuthenticatedResponse>
{
    public async Task<Result<AuthenticatedResponse>> HandleAsync(
        RegisterCommand command,
        CancellationToken ct)
    {
        var normalizeEmail = userManager.NormalizeEmail(command.Email);
        
        if(!await otpManager.VerifyAsync(normalizeEmail, command.OtpCode, ct))
            return AuthenticationErrorDescriber.OtpIsInvalid;

        var user = await GetOrCreateUserAsync(command, normalizeEmail);
        
        var createdSession = sessionManager.Create(user, command.RememberMe);
        
        await unitOfWork.SaveChangesAsync(ct);

        return BuildAuthenticatedResponse(command, user, createdSession);
    }
    
    
    private async Task<User> GetOrCreateUserAsync(
        RegisterCommand command,
        string normalizedEmail)
    {
        var existingUser = await userManager.FindByEmailAsync(normalizedEmail);
        if (existingUser is not null)
            return existingUser;

        var user = new User
        {
            Id = Guid.CreateVersion7(),
            Email = command.Email,
            FirstName = command.FirstName,
            LastName = command.LastName,
            EmailConfirmed = true
        };
        
        await userManager.CreateAsync(user);
        
        return user;
    }

    private Result<AuthenticatedResponse> BuildAuthenticatedResponse(
        RegisterCommand command,
        User user,
        CreatedSession createdSession)
    {
        var jwtToken = jwtTokenGenerator.GenerateToken(
            new JwtClaims(
                user.Id,
                createdSession.Session.Id,
                user.NormalizedEmail!,
                user.SecurityStamp!));

        return Result<AuthenticatedResponse>.Success(
            new AuthenticatedResponse(
                user.FirstName,
                user.LastName,
                user.Email!,
                jwtToken.Value,
                jwtToken.ExpiresAt,
                createdSession.Token,
                command.RememberMe
                    ? createdSession.Session.ExpiresAt
                    : null));
    }
}
