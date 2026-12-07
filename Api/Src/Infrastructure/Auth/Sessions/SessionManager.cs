using System.Security.Cryptography;
using Application.Shared.Contracts.Authentication.Sessions;
using Core.Entities.Identity;
using Infrastructure.Auth.Sessions.Options;
using Infrastructure.Cryptography.Sha256;
using Infrastructure.Persistence.PgSql.Stores.Sessions;
using Microsoft.Extensions.Options;

namespace Infrastructure.Auth.Sessions;

internal sealed class SessionManager(
    HmacSha256Hasher hasher,
    SessionStore sessionStore,
    IOptions<SessionOptions> options) : ISessionManager
{

    private SessionOptions SessionOptions => options.Value;
    
    public CreatedSession Create(User user, bool rememberMe)
    {
        var token = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(SessionOptions.TokenSizeInBytes));
        
        var session = new Session()
        {
            Id = Guid.CreateVersion7(),
            SecretHash = hasher.Hash(token),
            ExpiresAt = DateTime.UtcNow
                .AddDays(SessionOptions.GetExpirationDays(rememberMe)),
            User = user
        };
        
        sessionStore.Add(session);

        return new CreatedSession(session, token);
    }
}