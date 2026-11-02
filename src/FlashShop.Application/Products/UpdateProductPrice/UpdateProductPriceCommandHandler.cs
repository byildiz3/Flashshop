using FlashShop.Application.Common.Interfaces;
using FlashShop.Application.Common.Messaging;
using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace FlashShop.Application.Products.UpdateProductPrice
{
    internal sealed class UpdateProductPriceCommandHandler(IAppDbContext db) : IRequestHandler<UpdateProductPriceCommand, bool>
    {
        public async Task<bool> Handle(UpdateProductPriceCommand request, CancellationToken cancellationToken)
        {
            var product = await db.Products.FindAsync([request.ProductId], cancellationToken);
            if (product is null)
                return false;

            product.ChangePrice(request.NewPrice);
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
