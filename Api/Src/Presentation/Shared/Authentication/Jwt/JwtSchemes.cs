using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Presentation.Shared.Authentication.Jwt;

public static class JwtSchemes
{
    public const string AuthenticationScheme = JwtBearerDefaults.AuthenticationScheme;
    public const string RefreshScheme = "Refresh";
}