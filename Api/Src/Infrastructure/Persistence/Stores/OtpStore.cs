using Application.Shared.Contracts.Persistence.Otps;
using Dapper;
using Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Persistence.Stores;

internal sealed class OtpStore(AppDbContext context) : IOtpStore
{
    public async Task StoreAsync(
        string destination,
        string codeHash,
        DateTime expiresAt,
        int maxAttempts,
        CancellationToken ct) 
        => await context.Database.ExecuteSqlInterpolatedAsync($"""
                                                            INSERT INTO otp."OtpChallenges"
                                                                ("Destination", "CodeHash", "ExpiresAt", "Attempts")
                                                            VALUES
                                                                ({destination}, {codeHash}, {expiresAt}, {maxAttempts})
                                                            ON CONFLICT ("Destination")
                                                            DO UPDATE SET
                                                                "CodeHash" = EXCLUDED."CodeHash",
                                                                "ExpiresAt" = EXCLUDED."ExpiresAt",
                                                                "Attempts" = EXCLUDED."Attempts";
                                                            """, cancellationToken: ct);

    public async Task<string?> ConsumeAsync(
        string destination,
        CancellationToken cancellationToken)
    {

        var connection = context.Database.GetDbConnection();
        
        const string sql = """
                           UPDATE otp."OtpChallenges"
                           SET "Attempts" = "Attempts" - 1
                           WHERE "Destination" = @destination
                             AND "ExpiresAt" > NOW()
                             AND "Attempts" > 0
                           RETURNING "CodeHash";
                           """;
        
        return await connection.ExecuteScalarAsync<string?>(
            new CommandDefinition(
                sql,
                new { destination },
                transaction: context.Database.CurrentTransaction?.GetDbTransaction(),
                cancellationToken: cancellationToken));
    }
}