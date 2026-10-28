using System.Diagnostics;
using System.Globalization;

namespace FlashShop.Api.Middleware
{
    public sealed class RequestTimingMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            var start = Stopwatch.GetTimestamp();

            context.Response.OnStarting(() =>
            {
                var elepsedMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                context.Response.Headers["Server-Timing"] = $"app:dur={elepsedMs.ToString("F1", CultureInfo.InvariantCulture)}";
                return Task.CompletedTask;
            });

            await next(context);
        }

        
    }
}
