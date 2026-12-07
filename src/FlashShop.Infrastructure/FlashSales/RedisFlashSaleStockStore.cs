using FlashShop.Application.Common.Interfaces;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Infrastructure.FlashSales
{
    internal sealed class RedisFlashSaleStockStore(IConnectionMultiplexer redis) : IFlashSaleStockStore
    {
        private IDatabase Db => redis.GetDatabase();
        private static string StockKey(int saleId) => $"flash:{{{saleId}}}:stock";
        public Task InitilizeAsync(int saleId, int quantity, TimeSpan timeToLive) =>
            Db.StringSetAsync(StockKey(saleId), quantity, timeToLive, When.NotExists);

        private static string BuyersKey(int saleId) => $"flash:{{{saleId}}}:buyers";
        private const string ReserveScript = """

            local stock = redis.call('GET',KEYS[1])
            if not stock then return -3 end

            if redis.call('SISMEMBER',KEYS[2],ARGV[1])  == 1 then return -2 end

            if tonumber(stock) <= 0 then return -1 end

            redis.call('DECR',KEYS[1])
            redis.call('SADD',KEYS[2],ARGV[1])

            redis.call('PEXPIRE',KEYS[2],redis.call('PTTL',KEYS[1]))

            return 1
            """;
        public async Task<ReservationStatus> TryReserveAsync(int saleId, int userId)
        {
            var result = (int)await Db.ScriptEvaluateAsync(ReserveScript, [StockKey(saleId), BuyersKey(saleId)], [userId]);

            return result switch
            {
                1 => ReservationStatus.Reserved,
                -1 => ReservationStatus.SoldOut,
                -2 => ReservationStatus.AlreadyBought,
                _ => ReservationStatus.NotLoaded
            };
        }


        private const string ReleaseScript = """

            if redis.call('EXISTS',KEYS[1]) == 0 then return 0 end

            if redis.call('SREM',KEYS[2],ARGV[1]) == 1 then
               redis.call('INCR',KEYS[1])
               return 1
            end

            return 0
            """;

        public Task ReleaseAsync(int saleId, int userId) =>
            Db.ScriptEvaluateAsync(ReleaseScript, [StockKey(saleId), BuyersKey(saleId)], [userId]);




        private const string SyncStockScript = """
            local current = redis.call('GET',KEYS[1])
            if current then
                redis.call('SET',KEYS[1],ARGV[1],'KEEPTTL')
                return tonumber(current)
            end

            redis.call('SET',KEYS[1],ARGV[1],'EX',ARGV[2])
            return -1
            """;

        public async Task<int?> SyncStockAsync(int saleId, int remaining, TimeSpan timeToLive)
        {
            var previous = (int) await Db.ScriptEvaluateAsync(SyncStockScript, [StockKey(saleId)], [remaining, (long)timeToLive.TotalSeconds]);
            return previous == -1 ? null : previous;
        }
    }
}
