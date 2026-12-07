using Core.Entities.Identity;
using StackExchange.Redis;
using IDatabase = StackExchange.Redis.IDatabase;

namespace Infrastructure.Persistence.Redis.Stores;

internal sealed class OtpStore(IConnectionMultiplexer connectionMultiplexer)
{
    private const string Prefix = "otp";
    private readonly IDatabase _db = connectionMultiplexer.GetDatabase();
    
    public async Task StoreAsync(Otp otp,  CancellationToken ct)
    {
        var key = $"{Prefix}:{otp.Destination}";

        var transaction = _db.CreateTransaction();
        
        _ = transaction.HashSetAsync(
            key,
            [
                new HashEntry(nameof(Otp.CodeHash), otp.CodeHash),
                new HashEntry(nameof(Otp.ExpiresAt), otp.ExpiresAt.ToUnixTimeSeconds()),
                new HashEntry(nameof(Otp.MaxAttempts), otp.MaxAttempts)
            ]);
        
        _ = transaction.KeyExpireAsync(key, otp.ExpiresAt - DateTimeOffset.UtcNow);

        await transaction.ExecuteAsync();
    }
    

    public async Task<Otp?> ConsumeAsync(string destination, CancellationToken ct)
    {
        var key = $"{Prefix}:{destination}";
        
        var transaction = _db.CreateTransaction();

        transaction.AddCondition(Condition.KeyExists(key));
        
        _ = transaction.HashDecrementAsync(key, nameof(Otp.MaxAttempts));
        var fieldTasks = transaction.HashGetAllAsync(key);

        if (!await transaction.ExecuteAsync())
            return null;

        var fields = await fieldTasks;
        
        var hash = fields.ToDictionary(
            entry => entry.Name.ToString(),
            entry => entry.Value.ToString());

        return new Otp()
        {
            Destination = destination,
            CodeHash = hash[nameof(Otp.CodeHash)],
            ExpiresAt = DateTimeOffset.FromUnixTimeSeconds(long.Parse(hash[nameof(Otp.ExpiresAt)])),
            MaxAttempts = int.Parse(hash[nameof(Otp.MaxAttempts)])
        };
    }

    public async Task RemoveAsync(string destination)
    {
        var key = $"{Prefix}:{destination}";

        await _db.KeyDeleteAsync(key);
    }
}