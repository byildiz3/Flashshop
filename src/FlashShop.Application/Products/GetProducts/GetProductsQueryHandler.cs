using FlashShop.Application.Common.Interfaces;
using FlashShop.Application.Common.Messaging;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Products.GetProducts
{
    internal sealed class GetProductsQueryHandler(IAppDbContext db) : IRequestHandler<GetProductsQuery, List<ProductDto>>
    {
        public async Task<List<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            var page = Math.Max(request.Page, 1);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            var query = db.Products.AsNoTracking();
            if (request.CategoryId is not null)
                query = query.Where(p => p.CategoryId == request.CategoryId);

            return await query.OrderBy(p => p.Id)
                .Skip((page == 1 ? page : page - 1 ) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductDto(p.Id, p.Name, p.Price, p.Stock, p.Category.Name))
                .ToListAsync(cancellationToken);
        }
    }
}
