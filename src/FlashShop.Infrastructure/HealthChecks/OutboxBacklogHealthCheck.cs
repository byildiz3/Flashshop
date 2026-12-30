using FlashShop.Application.Common.Interfaces;
using FlashShop.Infrastructure.Persistence;
using MassTransit.EntityFrameworkCoreIntegration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Infrastructure.HealthChecks
{
    public sealed class OutboxBacklogHealthCheck(AppDbContext dbContext, IConfiguration configuration) : IHealthCheck
    {
        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            var threshold = configuration.GetValue("HealthChecks:OutboxBacklogThreshold",100);
            var pending = await dbContext.Set<OutboxMessage>().CountAsync(cancellationToken);

            var data = new Dictionary<string, object>
            {
                ["pendingMessages"] = pending,
                ["threshold"] = threshold
            };

            if (pending <= threshold)
                return HealthCheckResult.Healthy($"Outbox'ta bekleyen {pending} mesaj var.", data);

            return new HealthCheckResult(context.Registration.FailureStatus, $"Outbox'ta gönderilmeyi bekleyen {pending} mesaj var (eşik: {threshold})");
        }
    }
}
