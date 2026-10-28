using FlashShop.Application.Common.Interfaces;
using FlashShop.Application.Common.Messaging;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Products.GetProductById
{
    internal sealed class GetProductByIdQueryHandler(IAppDbContext db) : IRequestHandler<GetProductByIdQuery, ProductDto?>
    {
        public Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken) =>
             db.Products.AsNoTracking()
                .Where(p => p.Id == request.Id)
                .Select(p => new ProductDto(p.Id, p.Name, p.Price, p.Stock, p.Category.Name))
                .FirstOrDefaultAsync(cancellationToken);

    }
}
