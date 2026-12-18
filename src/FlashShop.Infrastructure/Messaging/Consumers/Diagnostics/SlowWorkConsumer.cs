using FlashShop.Contracts.Diognostics;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Infrastructure.Messaging.Consumers.Diagnostics
{
    public sealed class SlowWorkConsumer(
    IConfiguration configuration,
    IConnectionMultiplexer redis,
    TimeProvider timeProvider,
    ILogger<SlowWorkConsumer> logger) : IConsumer<SlowWorkRequested>
    {
        // Senaryodaki "ürün sayfası cache'i". Burada son işlenen Index'i tutuyoruz.
        private const string LastIndexKey = "slow-work:last-index";

        // Versiyon kontrolü: "Gelen versiyon, kayıtlı olandan YENİYSE yaz, değilse dokunma."
        // Okuma, karşılaştırma ve yazma tek bir Lua script'inde. Böylece iki consumer aynı anda
        // okuyup ikisi de "ben yeniyim" diyemiyor (atomik işlem).
        private const string SetIfNewerScript = """
        local current = tonumber(redis.call('GET', KEYS[1]) or '0')
        if tonumber(ARGV[1]) > current then
            redis.call('SET', KEYS[1], ARGV[1])
            return 1
        end
        return 0
        """;

        private static int _processedCount;

        public async Task Consume(ConsumeContext<SlowWorkRequested> context)
        {
            var message = context.Message;

            var delaySeconds = configuration.GetValue("SlowWork:DelaySeconds", 1);
            var jitterMs = configuration.GetValue("SlowWork:JitterMilliseconds", 0);
            var useVersionCheck = configuration.GetValue("SlowWork:UseVersionCheck", false);

            // Senaryo adımı 1: "İş" rastgele bir süre sürüyor.
            // Sabit süre + 0 ile jitterMs arasında rastgele bir ek. Mesajlar artık farklı anlarda bitecek.
            var duration = TimeSpan.FromSeconds(delaySeconds)
                         + TimeSpan.FromMilliseconds(Random.Shared.Next(0, jitterMs + 1));
            await Task.Delay(duration, context.CancellationToken);

            // Senaryo adımı 2: İş bitti, "son durumu" cache'e yaz.
            var db = redis.GetDatabase();
            string outcome;

            if (useVersionCheck)
            {
                // Korumalı yol: Eski bir mesaj yeni değerin üzerine yazamaz.
                var written = (int)await db.ScriptEvaluateAsync(
                    SetIfNewerScript,
                    new RedisKey[] { LastIndexKey },
                    new RedisValue[] { message.Index });

                outcome = written == 1 ? "yazıldı" : "ESKİ MESAJ, atlandı";
            }
            else
            {
                // Korumasız yol: Son biten kazanır. Fiyat senaryosundaki hata tam olarak bu.
                await db.StringSetAsync(LastIndexKey, message.Index);
                outcome = "yazıldı (kontrolsüz)";
            }

            var processed = Interlocked.Increment(ref _processedCount);

            logger.LogInformation(
                "PID {Pid} | Index {Index}/{Count} | {Outcome} | işlenen: {Processed} | süre: {Elapsed}",
                Environment.ProcessId, message.Index, message.Count, outcome, processed,
                timeProvider.GetUtcNow() - message.RequestedAt);
        }
    }

}
