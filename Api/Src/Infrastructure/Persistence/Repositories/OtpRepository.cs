using Application.Shared.Contracts.Persistence.Otps;
using Infrastructure.Options;
using Infrastructure.Persistence.Contexts;
using Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Infrastructure.Persistence.Repositories;

internal sealed class OtpRepository(
    AppDbContext context,
    IOptions<OtpOptions> otpOptions) : IOtpRepository
{
    public async Task StoreAsync(
        string email,
        string codeHash,
        CancellationToken ct)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(otpOptions.Value.DurationInMin);

        await context.Database.ExecuteSqlInterpolatedAsync($"""
                                                            INSERT INTO "OtpChallenges"
                                                                ("Email", "CodeHash", "ExpiresAt", "Attempts")
                                                            VALUES
                                                                ({email}, {codeHash}, {expiresAt}, {otpOptions.Value.MaxAttempts})
                                                            ON CONFLICT ("Email")
                                                            DO UPDATE SET
                                                                "CodeHash" = EXCLUDED."CodeHash",
                                                                "ExpiresAt" = EXCLUDED."ExpiresAt",
                                                                "Attempts" = EXCLUDED."Attempts";
                                                            """, cancellationToken: ct);
    }

    public Task<string?> GetAsync(string email, CancellationToken ct)
        => context.Set<OtpChallenge>()
            .Where(o =>
                o.Email == email &&
                o.ExpiresAt > DateTime.UtcNow &&
                o.Attempts > 0)
            .Select(o => o.CodeHash)
            .FirstOrDefaultAsync(cancellationToken: ct);
    
    public async Task<string?> ConsumeAsync(string email, string codeHash, CancellationToken ct) 
        => await context.Database
            .SqlQuery<string>($"""
                               UPDATE "OtpChallenges"
                               SET "Attempts" = "Attempts" - 1
                               WHERE "Email" = {email}
                                 AND "ExpiresAt" > NOW()
                                 AND "Attempts" > 0
                                 AND "CodeHash" = {codeHash}
                               RETURNING "CodeHash";
                               """)
            .FirstOrDefaultAsync(ct);
}

