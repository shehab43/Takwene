using Microsoft.AspNetCore.Http;

namespace Web.Api.Infrastructure;

public sealed class RefreshTokenCookieOptions
{
    public const string SectionName = "RefreshTokenCookie";

    public SameSiteMode SameSite { get; init; } = SameSiteMode.Lax;
    public bool Secure { get; init; } = true;
    public string Path { get; init; } = "/api/v1/auth";
}

public static class RefreshTokenCookies
{
    public const string CookieName = "refresh_token";

    public static void SetRefreshTokenCookie(this HttpResponse response, string rawToken, int maxAgeDays, RefreshTokenCookieOptions options)
    {
        var cookieOptions = BuildBaseOptions(options);
        cookieOptions.Expires = DateTimeOffset.UtcNow.AddDays(maxAgeDays);
        response.Cookies.Append(CookieName, rawToken, cookieOptions);
    }

    public static void ClearRefreshTokenCookie(this HttpResponse response, RefreshTokenCookieOptions options)
    {
        response.Cookies.Delete(CookieName, BuildBaseOptions(options));
    }

    private static CookieOptions BuildBaseOptions(RefreshTokenCookieOptions options) => new()
    {
        HttpOnly = true,
        Secure = options.Secure,
        SameSite = options.SameSite,
        Path = options.Path,
        IsEssential = true
    };
}
