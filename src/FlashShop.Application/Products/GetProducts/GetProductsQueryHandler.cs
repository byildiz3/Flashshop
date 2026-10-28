using FlashShop.Application.Common.Interfaces;
using FlashShop.Application.Common.Messaging;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Products.GetProducts
{
    internal sealed class GetProductsQueryHandler(IAppDbContext db,ICacheService cache) : IRequestHandler<GetProductsQuery, List<ProductDto>>
    {
        private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(5);
        public async Task<List<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            var page = Math.Max(request.Page, 1);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            var cacheKey = $"products:list:cat={request.CategoryId?.ToString() ?? "all"}:page={page}:size={pageSize}";

            var cached = await cache.GetAsync<List<ProductDto>>(cacheKey);
            if(cached is not null)
                return cached;


            var query = db.Products.AsNoTracking();
            if (request.CategoryId is not null)
                query = query.Where(p => p.CategoryId == request.CategoryId);

            var products= await query.OrderBy(p => p.Id)
                .Skip((page == 1 ? page : page - 1 ) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductDto(p.Id, p.Name, p.Price, p.Stock, p.Category.Name))
                .ToListAsync(cancellationToken);

            await cache.SetAsync(cacheKey, products, CacheTtl);
            return products;
        }
    }
}
