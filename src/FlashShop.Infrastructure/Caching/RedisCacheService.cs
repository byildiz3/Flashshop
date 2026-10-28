using FlashShop.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace FlashShop.Infrastructure.Caching
{
    internal sealed class RedisCacheService(IConnectionMultiplexer redis, ILogger<RedisCacheService> logger) : ICacheService
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
        public async Task<T?> GetAsync<T>(string key)
        {
            try
            {
                var value = await redis.GetDatabase().StringGetAsync(key);
                return value.IsNullOrEmpty ? default : JsonSerializer.Deserialize<T>(value.ToString(), JsonOptions);
            }
            catch (Exception ex) when (ex is RedisException or RedisTimeoutException)
            {
                logger.LogWarning(ex, "Cache okuma hatası. Key: {Key}", key);
                return default;
            }
        }

        public async Task RemoveAsync(string key)
        {
            try
            {
                await redis.GetDatabase().KeyDeleteAsync(key);
            }
            catch (Exception ex) when (ex is RedisException or RedisTimeoutException)
            {
                logger.LogWarning(ex, "Cache silme hatası. Key: {Key}", key);
            }
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan ttl)
        {
            try
            {
                var json = JsonSerializer.Serialize(value, JsonOptions);
                await redis.GetDatabase().StringSetAsync(key, json, expiry: ttl);
            }
            catch (Exception ex) when (ex is RedisException or RedisTimeoutException)
            {
                logger.LogWarning(ex, "Cache yazma hatası. Key: {Key}", key);
            }
        }
    }
}
