using FlashShop.Api.Extensions;
using FlashShop.Api.RateLimiting;
using FlashShop.Application.Common.Interfaces;
using System.Globalization;

namespace FlashShop.Api.Middleware
{
    public class RateLimitMiddleware(RequestDelegate next,IRateLimiter limiter)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            var rule = context.GetEndpoint()?.Metadata.GetMetadata<RedisRateLimitAttribute>();
            if (rule == null)
            {
                await next(context);
                return;
            }

            var identity = context.User.Identity?.IsAuthenticated == true ? $"user:{context.User.GetUserId()}" : $"ip:{context.Connection.RemoteIpAddress}";

            var result = await limiter.CheckAsync(rule.Policy, identity, rule.Limit, TimeSpan.FromSeconds(rule.WindowSeconds));

            if (result.IsAllowed)
            {
                await next(context);
                return;
            }

            var retryAfterSeconds = (int)Math.Ceiling(result.RetryAfter.TotalSeconds);
            context.Response.Headers.RetryAfter = retryAfterSeconds.ToString(CultureInfo.InvariantCulture);

            await Results.Problem(
                statusCode: StatusCodes.Status429TooManyRequests,
                title: "Çok fazla deneme yaptınız. Lütfen biraz sonra tekrar deneyiniz").ExecuteAsync(context);
        }

    }
}
