using FlashShop.Application.Common.Interfaces;
using FlashShop.Infrastructure.Authentication;
using FlashShop.Infrastructure.BackgroundJobs;
using FlashShop.Infrastructure.Caching;
using FlashShop.Infrastructure.Carts;
using FlashShop.Infrastructure.FlashSales;
using FlashShop.Infrastructure.Locking;
using FlashShop.Infrastructure.Persistence;
using FlashShop.Infrastructure.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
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
            var redisConnection = ConnectionMultiplexer.Connect(configuration.GetConnectionString("Redis"));
            services.AddSingleton<IConnectionMultiplexer>(redisConnection);
            services.AddStackExchangeRedisCache(options =>
            {
                options.ConnectionMultiplexerFactory = () => Task.FromResult<IConnectionMultiplexer>(redisConnection);
            });

            services.AddHybridCache(options =>
            {
                options.DefaultEntryOptions = new HybridCacheEntryOptions
                {
                    Expiration = TimeSpan.FromMinutes(5),
                    LocalCacheExpiration = TimeSpan.FromSeconds(30)
                };
            });

            services.AddSingleton<ICacheService, RedisCacheService>();
            services.AddSingleton<ICartRepository, RedisCartRepository>();
            services.AddSingleton<IPasswordHasher, PasswordHasher>();
            services.AddSingleton<IRefreshTokenStore, RedisRefreshTokenStore>();

            services.AddOptions<JwtOptions>()
                .Bind(configuration.GetSection(JwtOptions.SectionName))
                .Validate(o => o.SecretKey.Length >= 32, "Jwt:SecretKey en az 32 karakter olmalı")
                .ValidateOnStart();
            services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddSingleton<IRateLimiter, RedisRateLimiter>();
            services.AddSingleton<IFlashSaleStockStore, RedisFlashSaleStockStore>();
            services.AddSingleton<IDistributedLock, RedisDistributedLock>();
            services.AddHostedService<FlashSaleReconciliationService>();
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
