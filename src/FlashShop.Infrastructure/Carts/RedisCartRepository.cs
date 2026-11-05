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

        private static RedisKey GuestCartKey(Guid cartId) => $"cart:guest:{cartId:N}";



        public async Task<IReadOnlyDictionary<int, int>> GetItemAsync(Guid cartId)
        {
            var key = GuestCartKey(cartId);
            var transaction = redis.GetDatabase().CreateTransaction();

            var entriesTask =transaction.HashGetAllAsync(key);
            _ = transaction.KeyExpireAsync(key, CartTtl);
            await transaction.ExecuteAsync();
            var entries = await entriesTask;
            return entries.ToDictionary(e => (int)e.Name, e => (int)e.Value);
        }

      

        public async Task RemoveItemAsync(Guid cartId, int productId)
        {
            var key = GuestCartKey (cartId);
            var transaction = redis.GetDatabase().CreateTransaction();
            _ = transaction.HashDeleteAsync(key, productId);
            _ = transaction.KeyExpireAsync(key,CartTtl);
            await transaction.ExecuteAsync();
        }

        public async Task SetQuantityAsync(Guid cartId, int productId, CartQuantity quantity)
        {
            var key = GuestCartKey (cartId);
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

        public async Task<int?> TryIncrementAsync(Guid cartId, int productId, int maxQuantity)
        {
            var result = await redis.GetDatabase().ScriptEvaluateAsync(IncrementScript, [GuestCartKey(cartId)], [productId, maxQuantity, (long)CartTtl.TotalSeconds]);
            var newQuantity = (int)result;
            return newQuantity == -1 ? null : newQuantity;
        }
    }
}
