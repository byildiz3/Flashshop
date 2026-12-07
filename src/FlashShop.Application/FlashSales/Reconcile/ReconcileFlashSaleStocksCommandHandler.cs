using FlashShop.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens.Experimental;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.FlashSales.Reconcile
{
    internal sealed class ReconcileFlashSaleStocksCommandHandler(IAppDbContext db, IFlashSaleStockStore stockStore, IDistributedLock distributedLock, TimeProvider timeProvider, ILogger<ReconcileFlashSaleStocksCommandHandler> logger) : IRequestHandler<ReconcileFlashSaleStocksCommand, int>
    {
        private static readonly TimeSpan LockExpiry = TimeSpan.FromSeconds(30);
        public async Task<int> Handle(ReconcileFlashSaleStocksCommand request, CancellationToken cancellationToken)
        {
            await using var lockHandle = await distributedLock.TryAcquireAsync("flash-sale-reconcile", LockExpiry);
            if (lockHandle == null)
            {
                logger.LogDebug("Uzlaştırma kilidi başka bir instance'ta, bu tur atlandı");
                return 0;
            }

            var now = timeProvider.GetUtcNow();

            var sales = await db.FlashSales
                                .AsNoTracking()
                                .Where(x => x.EndsAt > now)
                                .Select(s => new
                                {
                                    s.Id,
                                    Remeining = s.TotalQuantity - s.SoldQuantity,
                                    s.EndsAt
                                })
                                .ToListAsync(cancellationToken);

            var correncted = 0;
            foreach (var sale in sales)
            {
                var timeToLive = sale.EndsAt.AddDays(1) - now;
                var previous = await stockStore.SyncStockAsync(sale.Id, sale.Remeining, timeToLive);
                if (previous != sale.Remeining)
                {
                    correncted++;
                    logger.LogInformation("Kampanya {SaleId}: Redis stoğu {Previous} => {Remeining} düzeltid,", sale.Id, previous?.ToString() ?? "yoktu", sale.Remeining);
                }
            }
            return correncted;
        }
    }
}
