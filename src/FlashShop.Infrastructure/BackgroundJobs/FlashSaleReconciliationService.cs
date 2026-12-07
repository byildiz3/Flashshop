using FlashShop.Application.FlashSales.Reconcile;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Infrastructure.BackgroundJobs
{
    internal sealed class FlashSaleReconciliationService(IServiceScopeFactory scopeFactory, ILogger<FlashSaleReconciliationService> logger) : BackgroundService
    {
        private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(Interval);
            while (await timer.WaitForNextTickAsync(stoppingToken)) 
            {
                await RunOnceAsync(stoppingToken);
            }
        }

        private async Task RunOnceAsync(CancellationToken cancellationToken)
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var sender = scope.ServiceProvider.GetRequiredService<ISender>();
                await sender.Send(new ReconcileFlashSaleStocksCommand(), cancellationToken);
            } 
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Flash sale stok uzlaştırması başarısız oldu, bir sonraki tur denenecek.");
            }
        }
    }
}
