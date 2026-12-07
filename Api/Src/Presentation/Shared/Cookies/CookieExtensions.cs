using Microsoft.Extensions.Options;
using Presentation.Shared.Cookies.Options;

namespace Presentation.Shared.Cookies;

public static class CookieExtensions
{
    public static TSuccess WithCookie<TSuccess>(
        this TSuccess result,
        HttpContext httpContext,
        string key,
        string value,
        CookieOptions cookieOptions) 
        where TSuccess : IResult
    {
        httpContext.Response.Cookies.Append(
            key, value, cookieOptions);

        return result;
    }


    public static OptionsBuilder<TOptions> AddCookieOptions<TOptions>(
        this IServiceCollection services, string sectionName)
        where TOptions : BaseCookieOptions
    {
        var optionsBuilder = services.AddOptions<TOptions>()
            .BindConfiguration(BaseCookieOptions.SectionName)
            .BindConfiguration(sectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IValidateOptions<TOptions>, BaseCookieOptionsValidator<TOptions>>();

        return optionsBuilder;
    }
}