namespace Presentation.Extensions;

public static class CookieExtensions
{
    public static IResult WithCookie(
        this IResult result,
        HttpContext httpContext,
        string key,
        string value,
        CookieOptions cookieOptions)
    {
        httpContext.Response.Cookies.Append(
            key, value, cookieOptions);

        return result;
    }
}