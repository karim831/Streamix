using System.Security.Cryptography;
using Application.Shared.Contracts.Authentication.Sessions;
using Domain.Identity.Sessions;
using Domain.Identity.Users;
using Infrastructure.Hashers;
using Infrastructure.Persistence.PgSql.Stores.Sessions;
using Microsoft.Extensions.Options;

namespace Infrastructure.Authentication.Sessions;

internal sealed class SessionManager(
    HmacSha256Hasher hasher,
    SessionStore sessionStore,
    IOptions<SessionOptions> options) : ISessionManager
{
    public CreatedSession Create(User user, bool rememberMe)
    {
        var token = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(options.Value.TokenSizeInBytes));
        
        var session = new Session()
        {
            Id = Guid.CreateVersion7(),
            SecretHash = hasher.Hash(token),
            ExpiresAt = DateTime.UtcNow
                .AddDays(options.Value.GetExpirationDays(rememberMe)),
            User = user
        };
        
        sessionStore.Add(session);

        return new CreatedSession(session, token);
    }
}