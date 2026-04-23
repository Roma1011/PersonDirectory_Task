using System.Globalization;

namespace PersonDirectory.EntryPoint.Middleware;

/// <summary>
/// Reads Accept-Language header (first tag) and sets CurrentCulture/UICulture.
/// Defaults to "en". Supported list lives in DI registration.
/// </summary>
public sealed class RequestCultureMiddleware
{
    private static readonly string[]        Supported = { "en", "ka" };
    private readonly        RequestDelegate _next;
    public RequestCultureMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext ctx)
    {
        var lang = ctx.Request.Headers.AcceptLanguage.ToString();
        var tag = lang.Split(',').FirstOrDefault()?.Split(';').FirstOrDefault()?.Trim();
        var pick = Supported.FirstOrDefault(s => string.Equals(s, tag, StringComparison.OrdinalIgnoreCase))
                   ?? Supported.FirstOrDefault(s =>
                       tag != null && tag.StartsWith(s, StringComparison.OrdinalIgnoreCase))
                   ?? "en";

        var culture = CultureInfo.GetCultureInfo(pick);
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
        await _next(ctx);
    }
}