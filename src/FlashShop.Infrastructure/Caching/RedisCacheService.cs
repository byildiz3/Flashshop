using FlashShop.Application.Common.Interfaces;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace FlashShop.Infrastructure.Caching
{
    internal sealed class RedisCacheService(IConnectionMultiplexer redis, HybridCache hybridCache, ILogger<RedisCacheService> logger) : ICacheService
    {
        private static readonly TimeSpan MaxLocalExpiration = TimeSpan.FromSeconds(30);
       

        public async Task<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, Task<T>> factory, TimeSpan expiration, CancellationToken cancellationToken = default)
        {
            var options = new HybridCacheEntryOptions
            {
                Expiration = expiration,
                LocalCacheExpiration = expiration < MaxLocalExpiration ? expiration : MaxLocalExpiration
            };

            return await hybridCache.GetOrCreateAsync(key, async ct => await factory(ct), options, cancellationToken: cancellationToken);
        }

        public async Task<long> GetVersionAsync(string group)
        {
            try
            {
                var value = await redis.GetDatabase().StringGetAsync($"{group}:version");
                return value.TryParse(out long version) ? version : 0;
            }
            catch (Exception ex) when (ex is RedisException or RedisTimeoutException)
            {
                logger.LogWarning(ex, "Cache versiyonu okunamadı. Group: {Group}", group);
                return 0;
            }
        }

        public async Task<long> IncrementVersionAsync(string group)
        {
            try
            {
                return await redis.GetDatabase().StringIncrementAsync($"{group}:version");
            }
            catch (Exception ex) when (ex is RedisException or RedisTimeoutException)
            {
                logger.LogWarning(ex, "Cache versiyonu arttırılamadı. Group: {Group}", group);
                return 0;
            }
        }

        public async Task RemoveAsync(string key)
        {
            try
            {
                await hybridCache.RemoveAsync(key);
            }
            catch (Exception ex) when (ex is RedisException or RedisTimeoutException)
            {
                logger.LogWarning(ex, "Cache silme hatası. Key: {Key}", key);
            }
        }

       
    }
}
