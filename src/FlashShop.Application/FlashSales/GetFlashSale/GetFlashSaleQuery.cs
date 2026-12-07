using FlashShop.Application.Common.Caching;
using FlashShop.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.FlashSales.GetFlashSale
{
    public sealed record GetFlashSaleQuery(int SaleId) : ICacheableQuery<FlashSaleDto?>
    {
        public string CacheKey => FlashSaleCacheKeys.Detail(SaleId);

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);

        public string? CacheGroup => null;
    }

    internal sealed class GetFlashSaleQueryHandler(IAppDbContext db) : IRequestHandler<GetFlashSaleQuery, FlashSaleDto?>
    {
        public Task<FlashSaleDto?> Handle(GetFlashSaleQuery request, CancellationToken cancellationToken) =>
            db.FlashSales.AsNoTracking()
            .Where(x => x.Id == request.SaleId)
            .Select(x => new FlashSaleDto(x.Id, x.ProductId, x.SalePrice, x.StartsAt, x.EndsAt))
            .FirstOrDefaultAsync(cancellationToken);

    }
}
