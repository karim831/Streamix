using Application.Shared.Contracts.Persistence.Otps;
using Infrastructure.Authentication.Otps;
using Infrastructure.Options;
using Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Infrastructure.Persistence.Repositories;

internal sealed class OtpRepository(
    AppDbContext context,
    IOptions<OtpOptions> otpOptions) : IOtpRepository
{
    public async Task StoreAsync(
        string destination,
        string codeHash,
        CancellationToken ct)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(otpOptions.Value.DurationInMin);

        await context.Database.ExecuteSqlInterpolatedAsync($"""
                                                            INSERT INTO otp."OtpChallenges"
                                                                ("Destination", "CodeHash", "ExpiresAt", "Attempts")
                                                            VALUES
                                                                ({destination}, {codeHash}, {expiresAt}, {otpOptions.Value.MaxAttempts})
                                                            ON CONFLICT ("Destination")
                                                            DO UPDATE SET
                                                                "CodeHash" = EXCLUDED."CodeHash",
                                                                "ExpiresAt" = EXCLUDED."ExpiresAt",
                                                                "Attempts" = EXCLUDED."Attempts";
                                                            """, cancellationToken: ct);
    }

    public async Task<string?> ConsumeAsync(string destination, string codeHash, CancellationToken ct) 
        => await context.Database
            .SqlQuery<string>($"""
                               UPDATE otp."OtpChallenges"
                               SET "Attempts" = "Attempts" - 1
                               WHERE "Destination" = {destination}
                                 AND "ExpiresAt" > NOW()
                                 AND "Attempts" > 0
                                 AND "CodeHash" = {codeHash}
                               RETURNING "CodeHash";
                               """)
            .FirstOrDefaultAsync(ct);
}

