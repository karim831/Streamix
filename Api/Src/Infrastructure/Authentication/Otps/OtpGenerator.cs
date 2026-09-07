using System.Security.Cryptography;
using Application.Shared.Contracts.Authentication.Otps;
using Microsoft.Extensions.Options;

namespace Infrastructure.Authentication.Otps;

internal sealed class OtpGenerator(IOptions<OtpOptions> options) : IOtpGenerator
{
    public OtpGenerated Generate()
    {
        var min = (int)Math.Pow(10, options.Value.Size - 1);
        var max = (int)Math.Pow(10, options.Value.Size);

        var code = RandomNumberGenerator.GetInt32(min, max);
        
        return new OtpGenerated(
            code.ToString(),
            DateTime.UtcNow.AddMinutes(options.Value.DurationInMin),
            options.Value.MaxAttempts);
    }
}