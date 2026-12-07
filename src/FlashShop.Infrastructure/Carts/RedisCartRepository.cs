using FlashShop.Application.Common.Interfaces;
using FlashShop.Domain.Carts;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace FlashShop.Infrastructure.Carts
{
    internal sealed class RedisCartRepository(IConnectionMultiplexer redis) : ICartRepository
    {
        private static readonly TimeSpan CartTtl = TimeSpan.FromDays(7);

        private static RedisKey CartKey(CartId cartId) => $"cart:{cartId.Value:N}";



        public async Task<IReadOnlyDictionary<int, int>> GetItemAsync(CartId cartId)
        {
            var key = CartKey(cartId);
            var transaction = redis.GetDatabase().CreateTransaction();

            var entriesTask =transaction.HashGetAllAsync(key);
            _ = transaction.KeyExpireAsync(key, CartTtl);
            await transaction.ExecuteAsync();
            var entries = await entriesTask;
            return entries.ToDictionary(e => (int)e.Name, e => (int)e.Value);
        }

      

        public async Task RemoveItemAsync(CartId cartId, int productId)
        {
            var key = CartKey (cartId);
            var transaction = redis.GetDatabase().CreateTransaction();
            _ = transaction.HashDeleteAsync(key, productId);
            _ = transaction.KeyExpireAsync(key,CartTtl);
            await transaction.ExecuteAsync();
        }

        public async Task SetQuantityAsync(CartId cartId, int productId, CartQuantity quantity)
        {
            var key = CartKey (cartId);
            var transaction = redis.GetDatabase().CreateTransaction();
            _ = transaction.HashSetAsync(key, productId, quantity.Value);
            _ = transaction.KeyExpireAsync(key, CartTtl);
            await transaction.ExecuteAsync();
        }

        private const string IncrementScript = """
    local current = tonumber(redis.call('HGET', KEYS[1], ARGV[1]) or '0')
    local updated = current + 1

    if updated > tonumber(ARGV[2]) then
        return -1
    end

    redis.call('HSET', KEYS[1], ARGV[1], updated)
    redis.call('EXPIRE', KEYS[1], ARGV[3])
    return updated
    """;

        public async Task<int?> TryIncrementAsync(CartId cartId, int productId, int maxQuantity)
        {
            var result = await redis.GetDatabase().ScriptEvaluateAsync(IncrementScript, [CartKey(cartId)], [productId, maxQuantity, (long)CartTtl.TotalSeconds]);
            var newQuantity = (int)result;
            return newQuantity == -1 ? null : newQuantity;
        }

        private const string MergeScript = """

            local items = redis.call('HGETALL',KEYS[1])
            if #items == 0 then
                return 0
            end

            local limit = tonumber(ARGV[1])

            for i = 1, #items, 2 do
                local productId = items[i]
                local guestQuantity = tonumber(items[i + 1])
                local userQuantity = tonumber(redis.call('HGET',KEYS[2],productId) or '0')
                redis.call('HSET',KEYS[2],productId,math.min(userQuantity + guestQuantity,limit ))
            end

            redis.call('DEL',KEYS[1])
            redis.call('EXPIRE',KEYS[2],ARGV[2])

            return #items / 2

            """;
        public async Task<int> MergeAsync(CartId source, CartId target, int maxQuantity)
        {
            var result = await redis.GetDatabase().ScriptEvaluateAsync(MergeScript, [CartKey(source), CartKey(target)], [maxQuantity, (long)CartTtl.TotalSeconds]);
            return (int)result;
        }
    }
}
