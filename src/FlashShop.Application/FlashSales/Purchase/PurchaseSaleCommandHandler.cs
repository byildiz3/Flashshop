using FlashShop.Application.Common.Interfaces;
using FlashShop.Application.Common.Results;
using FlashShop.Application.FlashSales.GetFlashSale;
using FlashShop.Domain.FlashSales;
using FlashShop.Domain.Orders;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.FlashSales.Purchase
{
    internal sealed class PurchaseSaleCommandHandler(ISender sender, TimeProvider timeProvider, IFlashSaleStockStore stockStore,IAppDbContext db,ILogger<PurchaseSaleCommandHandler> logger) : IRequestHandler<PurchaseSaleCommand, Result<int>>
    {
        public async Task<Result<int>> Handle(PurchaseSaleCommand request, CancellationToken cancellationToken)
        {
            var sale = await sender.Send(new GetFlashSaleQuery(request.SaleId), cancellationToken);
            if (sale == null)
                return Result<int>.Failure(FlashSaleErrors.NotFound);
            var now = timeProvider.GetUtcNow();
            if (!FlashSale.IsWithinWindow(sale.StartsAt, sale.EndsAt, now))
                return Result<int>.Failure(FlashSaleErrors.NotActive);

            var reservation = await stockStore.TryReserveAsync(request.SaleId, request.UserId);

            switch (reservation)
            { 
                case ReservationStatus.SoldOut:
                    return Result<int>.Failure(FlashSaleErrors.SoldOut);
                case ReservationStatus.AlreadyBought:
                    return Result<int>.Failure(FlashSaleErrors.AlreadyBought);
                case ReservationStatus.NotLoaded:
                    return Result<int>.Failure(FlashSaleErrors.Unavailable); 
            }
            try
            {
                var orderId = await PlaceOrderAsync(sale, request.UserId, now, CancellationToken.None);
                if(orderId == null)
                {
                    logger.LogWarning("Kampanya {SaleId}: Redis bilet verdi ama DB'de stok kalmamış. Reconciliation gerekli", sale.Id);
                    return Result<int>.Failure(FlashSaleErrors.SoldOut);
                }
                return Result<int>.Success(orderId.Value);

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Kampanya {SaleId}, kullanıcı {UserId}: Sipariş yazılamaı, bilet iade ediliyor", sale.Id, request.UserId);
                await TryReleaseTicketAsync(sale.Id, request.UserId);
                throw;
            }
        }

        private async Task TryReleaseTicketAsync(int saleId, int userId)
        {
            try
            {
                await stockStore.ReleaseAsync(saleId, userId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex,"Kampanya {SaleId},kullanıcı {UserId}: Bilet iade edilemedi (underselling)",saleId,userId);
            }
        }

        private async Task<int?> PlaceOrderAsync(FlashSaleDto sale,int userId,DateTimeOffset now,CancellationToken cancellationToken)
        {
            await using var transaction = await db.BeginTransactionAsync(cancellationToken);
            var updatedRows = await db.FlashSales
                                    .Where(s => s.Id == sale.Id && s.SoldQuantity < s.TotalQuantity)
                                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.SoldQuantity, x => x.SoldQuantity + 1), cancellationToken);
            if (updatedRows == 0)
                return null;

            var order = Order.CreateForFlashSale(userId, sale.Id, sale.ProductId, sale.SalePrice, now);
            db.Orders.Add(order);
            await db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return order.Id;
        }

        
    }
}
