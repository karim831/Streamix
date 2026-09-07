using System.Security.Cryptography;
using Application.Shared.Contracts.Authentication.Sessions;
using Microsoft.Extensions.Options;

namespace Infrastructure.Authentication.Sessions;

internal sealed class SessionTokenGenerator(
    IOptions<SessionOptions> options) : ISessionTokenGenerator
{
    public GeneratedSessionToken Generate(bool rememberMe)
    {
        var token = Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(options.Value.TokenSizeInBytes));

        var expiresAt = DateTime.UtcNow.AddDays(
            options.Value.GetExpirationDays(rememberMe));

        return new GeneratedSessionToken(
            token,
            expiresAt);
    }
}