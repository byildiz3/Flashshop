using FlashShop.Application.Common.Interfaces;
using FlashShop.Domain.Common;
using FlashShop.Infrastructure.Authentication;
using FlashShop.Infrastructure.BackgroundJobs;
using FlashShop.Infrastructure.Caching;
using FlashShop.Infrastructure.Carts;
using FlashShop.Infrastructure.FlashSales;
using FlashShop.Infrastructure.HealthChecks;
using FlashShop.Infrastructure.Locking;
using FlashShop.Infrastructure.Messaging;
using FlashShop.Infrastructure.Messaging.Consumers;
using FlashShop.Infrastructure.Messaging.Consumers.Diagnostics;
using FlashShop.Infrastructure.Notifications;
using FlashShop.Infrastructure.Persistence;
using FlashShop.Infrastructure.RateLimiting;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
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

            services.AddOptions<RabbitMqOptions>()
                .Bind(configuration.GetSection(RabbitMqOptions.SectionName))
                .ValidateOnStart();

            services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddSingleton<IRateLimiter, RedisRateLimiter>();
            services.AddSingleton<IFlashSaleStockStore, RedisFlashSaleStockStore>();
            services.AddSingleton<IDistributedLock, RedisDistributedLock>();
            services.AddHostedService<FlashSaleReconciliationService>();
            services.AddOptions<FakeEmailOptions>()
                .Bind(configuration.GetSection(FakeEmailOptions.SectionName));
            services.AddSingleton<IEmailSender, FakeEmailSender>();
            services.AddMassTransit(x =>
            {
                x.SetKebabCaseEndpointNameFormatter();
                x.AddEntityFrameworkOutbox<AppDbContext>(o =>
                {
                    o.UsePostgres();
                    o.UseBusOutbox();
                });
                x.AddConfigureEndpointsCallback((context, name, cfg) =>
                {
                    if (cfg is IRabbitMqReceiveEndpointConfigurator rabbit)
                        rabbit.SetQuorumQueue();

                    cfg.UseEntityFrameworkOutbox<AppDbContext>(context);
                });
                x.UsingRabbitMq((context, cfg) =>
                {
                    var options = context.GetRequiredService<IOptions<RabbitMqOptions>>().Value;
                    cfg.Host(options.Host, options.VirtualHost, h =>
                    {
                        h.Username(options.Username);
                        h.Password(options.Password);
                    });
                    cfg.UseMessageRetry(r =>
                    {
                        r.Intervals(TimeSpan.FromMilliseconds(100), TimeSpan.FromMilliseconds(500), TimeSpan.FromSeconds(1));
                        r.Ignore<FluentValidation.ValidationException>();
                        r.Ignore<DomainException>();
                    });
                    cfg.ConfigureEndpoints(context);
                });
                x.AddConsumer<CreateInvoiceConsumer>();
                x.AddConsumer<SendOrderEmailConsumer>();
                x.AddConsumer<SlowWorkConsumer>()
                .Endpoint(e =>
                {
                    e.ConcurrentMessageLimit = configuration.GetValue("SlowWork:ConcurrentMessageLimit", 1);
                    e.PrefetchCount = configuration.GetValue("SlowWork:PrefetchCount", 1);

                });
                x.ConfigureHealthCheckOptions(options =>
                {
                    options.Name = "masstransit";
                    options.MinimalFailureStatus = HealthStatus.Degraded;
                });
            });

            services.AddHealthChecks()
                    .AddDbContextCheck<AppDbContext>(name: "postgres", tags: ["ready"])
                    .AddRedis(serviceProvider => serviceProvider.GetRequiredService<IConnectionMultiplexer>(), name: "redis", failureStatus: HealthStatus.Degraded, tags: ["ready"])
                    .AddCheck<OutboxBacklogHealthCheck>(name: "outbox", failureStatus: HealthStatus.Degraded, tags: ["ready"]);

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
