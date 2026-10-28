using FlashShop.Application.Common.Interfaces;
using FlashShop.Infrastructure.Caching;
using FlashShop.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Infrastructure
{
    public static class DependecyInjection
    {
        public static IServiceCollection AddInfrastracture(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options => options.UseNpgsql(configuration.GetConnectionString("Postgres")));

            services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
            services.AddSingleton<IConnectionMultiplexer>(_ =>
                ConnectionMultiplexer.Connect(configuration.GetConnectionString("Redis")!));
            services.AddSingleton<ICacheService, RedisCacheService>();
            return services;
        }

        public static async Task VerifyRedisAsync(this IServiceProvider services)
        {
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("Redis");
            try
            {
                var redis = services.GetRequiredService<IConnectionMultiplexer>();
                var latency = await redis.GetDatabase().PingAsync();
                logger.LogInformation("Redis bağlantısı başarılı. Ping: {Latency} ms", latency.TotalMicroseconds);
            }
            catch (RedisConnectionException ex)
            {
                logger.LogWarning(ex, "Redis'e ulaşılamadı. Uygulama cache olmadan çalışmaya devam edecek.");

            }
        }
        public static async Task InitializeDatabaseAsync(this IServiceProvider services)
        { 
            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

            await db.Database.MigrateAsync();
            await DataSeeder.SeedAsync(db, logger);
        }
    }
}
