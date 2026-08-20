using System.Security.Cryptography;
using Application.Shared.Contracts.Authentication.Otps;
using Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace Infrastructure.Authentication.Otps;

internal sealed class OtpGenerator(IOptions<OtpOptions> options) : IOtpGenerator
{
    public string Generate()
    {
        var min = (int)Math.Pow(10, options.Value.Size - 1);
        var max = (int)Math.Pow(10, options.Value.Size);

        var code = RandomNumberGenerator.GetInt32(min, max);

        return code.ToString();
    }
}