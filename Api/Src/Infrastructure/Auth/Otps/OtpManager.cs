using System.Security.Cryptography;
using Application.Shared.Contracts.Authentication.Otps;
using Core.Entities.Identity;
using Infrastructure.Cryptography.Sha256;
using Infrastructure.Persistence.Redis.Stores;
using Microsoft.Extensions.Options;

namespace Infrastructure.Auth.Otps;

internal sealed class OtpManager(
    HmacSha256Hasher hasher,
    OtpStore otpStore,
    IOptions<OtpOptions> options) : IOtpManager
{
    private OtpOptions OtpOptions => options.Value;
    
    public async Task<string> CreateAsync(string destination, CancellationToken ct)
    {
        var min = (int)Math.Pow(10, OtpOptions.Size - 1);
        var max = (int)Math.Pow(10, OtpOptions.Size);

        var code = RandomNumberGenerator.GetInt32(min, max).ToString();

        var hash = hasher.Hash(code);

        var otp = new Otp()
        {
            Destination = destination,
            CodeHash = hash,
            ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(OtpOptions.DurationInMin),
            MaxAttempts = OtpOptions.MaxAttempts
        };

        await otpStore.StoreAsync(otp, ct);
        
        return code;
    }

    public async Task<bool> VerifyAsync(string destination, string code, CancellationToken ct)
    {
        var otp = await otpStore.ConsumeAsync(destination, ct);

        if (otp == null ||
            otp.ExpiresAt <= DateTimeOffset.UtcNow ||
            otp.MaxAttempts <= 0 ||
            !hasher.Verify(otp.CodeHash, code))
            return false;
        
        await otpStore.RemoveAsync(destination);
        
        return true;
    }
}