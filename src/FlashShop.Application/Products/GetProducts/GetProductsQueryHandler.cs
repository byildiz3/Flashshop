using FlashShop.Application.Common.Interfaces;
using FlashShop.Application.Common.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Products.GetProducts
{
    internal sealed class GetProductsQueryHandler(IAppDbContext db, ILogger<GetProductsQueryHandler> logger) : IRequestHandler<GetProductsQuery, List<ProductDto>>
    {
        private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(5);
        public async Task<List<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("-> GetProductsQueryHandler: veritabanından getiriliyor");

            var query = db.Products.AsNoTracking();
            if (request.CategoryId is not null)
                query = query.Where(p => p.CategoryId == request.CategoryId);

            return await query.OrderBy(p => p.Id)
                .Skip((request.NormalizedPage == 1 ? request.NormalizedPage : request.NormalizedPage - 1) * request.NormalizedPageSize)
                .Take(request.NormalizedPageSize)
                .Select(p => new ProductDto(p.Id, p.Name, p.Price, p.Stock, p.Category.Name))
                .ToListAsync(cancellationToken);

        }
    }
}
