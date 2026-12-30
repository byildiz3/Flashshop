using FlashShop.Application.Common.Diagnostics;
using FlashShop.Application.Common.Interfaces;
using FlashShop.Application.Common.Results;
using FlashShop.Application.FlashSales.GetFlashSale;
using FlashShop.Contracts.Orders;
using FlashShop.Domain.FlashSales;
using FlashShop.Domain.Orders;
using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.FlashSales.Purchase
{
    internal sealed class PurchaseSaleCommandHandler(ISender sender, TimeProvider timeProvider, IFlashSaleStockStore stockStore,IAppDbContext db,IPublishEndpoint publishEndpoint,ILogger<PurchaseSaleCommandHandler> logger) : IRequestHandler<PurchaseSaleCommand, Result<PurchaseResult>>
    {
        public async Task<Result<PurchaseResult>> Handle(PurchaseSaleCommand request, CancellationToken cancellationToken)
        {
            var sale = await sender.Send(new GetFlashSaleQuery(request.SaleId), cancellationToken);
            if (sale == null)
                return Result<PurchaseResult>.Failure(FlashSaleErrors.NotFound);
            var now = timeProvider.GetUtcNow();
            if (!FlashSale.IsWithinWindow(sale.StartsAt, sale.EndsAt, now))
                return Result<PurchaseResult>.Failure(FlashSaleErrors.NotActive);

            ReservationStatus reservation;
            using (var activity = FlashShopDiagnostics.ActivitySource.StartActivity("FlashSale.ReserveTicket"))
            {
                activity?.SetTag("flashshop.flash_sale.id", request.SaleId);
                reservation = await stockStore.TryReserveAsync(request.SaleId, request.UserId);
                activity?.SetTag("flashshop.reservation.status", reservation.ToString());
            }
            switch (reservation)
            { 
                case ReservationStatus.SoldOut:
                    return Result<PurchaseResult>.Failure(FlashSaleErrors.SoldOut);

                case ReservationStatus.AlreadyBought:                    
                    var existingOrderId = await FindExistingOrderIdAsync(request.SaleId, request.UserId, cancellationToken);                    
                    return existingOrderId == null ? Result<PurchaseResult>.Failure(FlashSaleErrors.OrderProcessing) : Result<PurchaseResult>.Success(new PurchaseResult(existingOrderId.Value, IsNew: false));

                case ReservationStatus.NotLoaded:
                    return Result<PurchaseResult>.Failure(FlashSaleErrors.Unavailable); 
            }
            try
            {
                var orderId = await PlaceOrderAsync(sale, request.UserId, now, CancellationToken.None);
                if(orderId == null)
                {
                    logger.LogWarning("Kampanya {SaleId}: Redis bilet verdi ama DB'de stok kalmamış. Reconciliation gerekli", sale.Id);
                    return Result<PurchaseResult>.Failure(FlashSaleErrors.SoldOut);
                }
                return Result<PurchaseResult>.Success(new PurchaseResult(orderId.Value,IsNew: true));

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Kampanya {SaleId}, kullanıcı {UserId}: Sipariş yazılamaı, bilet iade ediliyor", sale.Id, request.UserId);
                await TryReleaseTicketAsync(sale.Id, request.UserId);
                throw;
            }
        }

        private  Task<int?> FindExistingOrderIdAsync(int saleId, int userId, CancellationToken cancellationToken) =>
            db.Orders.AsNoTracking()
            .Where(o => o.FlashSaleId == saleId && o.UserId == userId)
            .Select(o => (int?)o.Id)
            .FirstOrDefaultAsync(cancellationToken);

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
            await publishEndpoint.Publish(new OrderPlaced(order.Id, order.UserId, order.FlashSaleId, order.TotalAmount, order.CreatedAt), cancellationToken);
            await db.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
            return order.Id;
        }

        
    }
}
