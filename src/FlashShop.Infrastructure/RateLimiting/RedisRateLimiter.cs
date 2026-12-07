using FlashShop.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Infrastructure.RateLimiting
{
    internal class RedisRateLimiter(IConnectionMultiplexer redis, ILogger<RedisRateLimiter> logger) : IRateLimiter
    {
        private IDatabase Db => redis.GetDatabase();
        private const string IncrementScript = """
            local count = redis.call('INCR',KEYS[1])
            if count == 1 then
                redis.call('EXPIRE',KEYS[1],ARGV[1])
            end
            return count
            """;
        public async Task<RateLimitResult> CheckAsync(string policy, string identity, int limit, TimeSpan window)
        {
            var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            var windowSeconds = (long)window.TotalSeconds;
            var bucket = now / windowSeconds;

            var key = $"ratelimit:{policy}:{identity}:{bucket}";
            var retryAfter = TimeSpan.FromSeconds((bucket + 1) * windowSeconds - now);

            try
            {
                var count =(long) await Db.ScriptEvaluateAsync(IncrementScript, [key], [(long)Math.Ceiling(retryAfter.TotalSeconds)]);
                return new RateLimitResult(count <= limit, retryAfter);
            }
            catch (Exception ex) when (ex is RedisException or RedisTimeoutException)
            {
                logger.LogWarning(ex, "Rate limiter'a ulaşılamadı. istek sınırlanmadan geçiriliyor. Policy : {policy}", policy);
                return new RateLimitResult(true, TimeSpan.Zero);
            }
        }
    }
}
