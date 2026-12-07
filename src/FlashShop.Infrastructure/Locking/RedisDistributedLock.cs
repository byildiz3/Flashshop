using FlashShop.Application.Common.Interfaces;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Infrastructure.Locking
{
    internal sealed class RedisDistributedLock(IConnectionMultiplexer redis) : IDistributedLock
    {
        private const string ReleaseScript = """
            if redis.call('GET',KEYS[1]) == ARGV[1] then
                return redis.call('DEL',KEYS[1])
            end
            return 0
            """;
        private IDatabase Db => redis.GetDatabase();
        public async Task<IAsyncDisposable?> TryAcquireAsync(string resource, TimeSpan expiry)
        {
            var key = $"lock:{resource}";

            var token = Guid.NewGuid().ToString("N");

            var acquired = await Db.StringSetAsync(key, token,expiry,When.NotExists);

            return acquired ? new LockHandle(Db, key, token) : null;

        }

        private sealed class LockHandle(IDatabase db, string key, string token) : IAsyncDisposable
        {
            public async ValueTask DisposeAsync() =>
                await db.ScriptEvaluateAsync(ReleaseScript, [key], [token]);
           
        }
    }

    
}
