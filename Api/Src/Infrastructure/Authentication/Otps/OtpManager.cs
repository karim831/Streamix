using System.Security.Cryptography;
using Application.Shared.Contracts.Authentication.Otps;
using Infrastructure.Hashers;
using Infrastructure.Persistence.Redis.Stores.Otps;
using Microsoft.Extensions.Options;

namespace Infrastructure.Authentication.Otps;

internal sealed class OtpManager(
    HmacSha256Hasher hasher,
    OtpStore otpStore,
    IOptions<OtpOptions> options) : IOtpManager
{
    public async Task<string> CreateAsync(string destination, CancellationToken ct)
    {
        var min = (int)Math.Pow(10, options.Value.Size - 1);
        var max = (int)Math.Pow(10, options.Value.Size);

        var code = RandomNumberGenerator.GetInt32(min, max).ToString();

        var hash = hasher.Hash(code);

        await otpStore.StoreAsync(new Otp(
            destination,
            hash,
            DateTime.UtcNow.AddMinutes(options.Value.DurationInMin),
            options.Value.MaxAttempts), ct);
        
        return code;
    }

    public async Task<bool> VerifyAsync(string destination, string code, CancellationToken ct)
    {
        var otp = await otpStore.ConsumeAsync(destination, ct);

        if (otp == null ||
            otp.ExpiresAt <= DateTime.UtcNow ||
            otp.MaxAttempts <= 0 ||
            !hasher.Verify(otp.CodeHash, code))
            return false;
        
        await otpStore.RemoveAsync(destination);
        
        return true;
    }
}