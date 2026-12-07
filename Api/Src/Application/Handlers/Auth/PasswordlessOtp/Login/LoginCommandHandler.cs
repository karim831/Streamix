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

namespace Application.Handlers.Auth.PasswordlessOtp.Login;

internal sealed class LoginCommandHandler(
    IUserManager userManager,
    IOtpManager otpManager,
    ISessionManager sessionManager,
    IUnitOfWork unitOfWork,
    IJwtTokenGenerator jwtTokenGenerator)
    : ICommandHandler<LoginCommand, AuthenticatedResponse>
{
    public async Task<Result<AuthenticatedResponse>> HandleAsync(
        LoginCommand command,
        CancellationToken ct)
    {
        var normalizedEmail = userManager.NormalizeEmail(command.Email);

        if (!await otpManager.VerifyAsync(normalizedEmail, command.OtpCode, ct))
            return AuthenticationErrorDescriber.OtpIsInvalid;

        var user = await userManager.FindByEmailAsync(normalizedEmail);
        if (user is null)
            return AuthenticationErrorDescriber.EmailNotFound;

        var createdSession = sessionManager.Create(user, command.RememberMe);

        await unitOfWork.SaveChangesAsync(ct);

        return BuildAuthenticatedResponse(command, user, createdSession);
    }

    private Result<AuthenticatedResponse> BuildAuthenticatedResponse(
        LoginCommand command,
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
