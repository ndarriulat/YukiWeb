using System.Text.Json;

namespace YukiWeb.Middleware;

public class VisitorLoggingMiddleware(
    RequestDelegate next,
    IHttpClientFactory httpClientFactory,
    ILogger<VisitorLoggingMiddleware> logger)
{
    private static readonly string[] SkippedPrefixes = ["/css", "/js", "/assets", "/favicon"];

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "";
        if (IsPageRequest(path))
        {
            var ip = ExtractIp(context);
            _ = LogVisitAsync(path, ip);
        }
        await next(context);
    }

    internal static bool IsPageRequest(string path) =>
        !SkippedPrefixes.Any(path.StartsWith);

    internal static string ExtractIp(HttpContext context) =>
        context.Request.Headers["X-Forwarded-For"].FirstOrDefault()
            ?.Split(',').FirstOrDefault()?.Trim()
        ?? context.Connection.RemoteIpAddress?.ToString()
        ?? "unknown";

    internal async Task LogVisitAsync(string path, string ip)
    {
        try
        {
            var client = httpClientFactory.CreateClient("geo");
            var json = await client.GetFromJsonAsync<JsonElement>(
                $"http://ip-api.com/json/{ip}?fields=status,country,city");

            if (json.GetProperty("status").GetString() == "success")
            {
                var city = json.GetProperty("city").GetString();
                var country = json.GetProperty("country").GetString();
                logger.LogInformation("Visit {Path} — {City}, {Country} ({IP})", path, city, country, ip);
            }
            else
            {
                logger.LogInformation("Visit {Path} — {IP} (geo lookup failed)", path, ip);
            }
        }
        catch (Exception ex)
        {
            logger.LogInformation("Visit {Path} — {IP} (geo error: {Error})", path, ip, ex.Message);
        }
    }
}
