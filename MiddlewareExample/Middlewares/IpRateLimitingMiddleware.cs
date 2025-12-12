using Microsoft.Extensions.Caching.Memory;

namespace MiddlewareExample.Middlewares;

public class IpRateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private static readonly MemoryCache _cache = new(new MemoryCacheOptions());

    private const int LIMIT = 5;
    private static readonly TimeSpan WINDOW = TimeSpan.FromMinutes(1);

    public IpRateLimitingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var Key = $"rateLimit_{ip}";

        var count = _cache.GetOrCreate(Key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = WINDOW;
            return 0;
        }); 

        if(count >= LIMIT)
        {
            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            await context.Response.WriteAsync($"Too many requests from {ip}");
            return;
        }

        _cache.Set(Key, count + 1);
        await _next(context);
    }
}
