using Application.Handlers.Auth.Shared.Describers;
using Application.Handlers.Auth.Shared.Responses;
using Application.Shared.Contracts.Authentication.Jwt;
using Application.Shared.Contracts.Authentication.Passkeys;
using Application.Shared.Contracts.Authentication.Sessions;
using Application.Shared.Contracts.Handlers;
using Application.Shared.Contracts.Persistence.UnitOfWork;
using Core.Results;

namespace Application.Handlers.Auth.Passkeys.SignInWithPasskey;

internal sealed class SignInWithPasskeyCommandHandler(
    IPasskeyManager passkeyManager,
    ISessionManager sessionManager,
    IJwtTokenGenerator jwtTokenGenerator,
    IUnitOfWork unitOfWork) : ICommandHandler<SignInWithPasskeyCommand, AuthenticatedResponse>
{
    public async Task<Result<AuthenticatedResponse>> HandleAsync(
        SignInWithPasskeyCommand command,
        CancellationToken ct)
    {
        var assertionResult = await passkeyManager.AssertAsync(command.Credential, ct);

        if (assertionResult.IsFailure)
            return assertionResult.Error;

        var user = assertionResult.Value;
        var createdSession = sessionManager.Create(user, command.RememberMe);

        await unitOfWork.SaveChangesAsync(ct);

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
                command.RememberMe ? createdSession.Session.ExpiresAt : null));
    }
}
