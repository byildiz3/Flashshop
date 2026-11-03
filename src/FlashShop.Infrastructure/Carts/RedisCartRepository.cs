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
            var entries = await redis.GetDatabase().HashGetAllAsync(GuestCartKey(cartId));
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
    }
}
