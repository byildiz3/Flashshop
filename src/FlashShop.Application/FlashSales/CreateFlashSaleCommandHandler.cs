using FlashShop.Application.Common.Interfaces;
using FlashShop.Application.Common.Results;
using FlashShop.Application.Products;
using FlashShop.Domain.FlashSales;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.FlashSales
{
    internal sealed class CreateFlashSaleCommandHandler(IAppDbContext db,TimeProvider timeProvider,IFlashSaleStockStore stockStore,ILogger<CreateFlashSaleCommandHandler> logger) : IRequestHandler<CreateFlashSaleCommand, Result<int>>
    {
        public async Task<Result<int>> Handle(CreateFlashSaleCommand request, CancellationToken cancellationToken)
        {
            var product = await db.Products.FindAsync([request.ProductId], cancellationToken);
            if (product is null)
                return Result<int>.Failure(ProductErrors.NotFound);
            var now = timeProvider.GetUtcNow();
            var sale = FlashSale.Create(product, request.SalePrice, request.Quantity, request.StartsAt, request.EndsAt, now);
            product.ReserveStock(request.Quantity);
            db.FlashSales.Add(sale);
            await db.SaveChangesAsync(cancellationToken);
            await TryWarmUpStockAsync(sale, now);
            return Result<int>.Success(sale.Id);

        }

        private async Task TryWarmUpStockAsync(FlashSale sale, DateTimeOffset now)
        {
            var timeToLive = sale.EndsAt.AddDays(1) - now;
            try
            {
                await stockStore.InitilizeAsync(sale.Id, sale.TotalQuantity, timeToLive);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning(ex, "Kampanya {SaleId} veritabanına kaydedildi ama stoğu Redis'e yüklenemedi", sale.Id);
              
            }
        }
    }
}
