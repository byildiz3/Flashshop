using FlashShop.Application.Common.Interfaces;
using FlashShop.Application.Common.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using MediatR;
namespace FlashShop.Application.Products.GetProductById
{
    internal sealed class GetProductByIdQueryHandler(IAppDbContext db,ILogger<GetProductByIdQueryHandler> logger) : IRequestHandler<GetProductByIdQuery, ProductDto?>
    {
        public Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            logger.LogInformation("-> GetProductByIdQueryHandler: veritabanından getiriliyor");

            return db.Products.AsNoTracking()
              .Where(p => p.Id == request.Id)
              .Select(p => new ProductDto(p.Id, p.Name, p.Price, p.Stock, p.Category.Name))
              .FirstOrDefaultAsync(cancellationToken);
        }
           

    }
}
