using FlashShop.Application.Common.Interfaces;
using FlashShop.Application.Products.GetProductById;
using FlashShop.Domain.Carts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Carts.SetCartItemQuantity
{
    internal sealed class SetCartItemQuantityCommandHandler(ISender sender, ICartRepository carts) : IRequestHandler<SetCartItemQuantityCommand, bool>
    {
        public async Task<bool> Handle(SetCartItemQuantityCommand request, CancellationToken cancellationToken)
        {
            var product = await sender.Send(new GetProductByIdQuery(request.ProductId), cancellationToken);
            if (product == null)
                return false;

            var quantity = CartQuantity.Create(request.Quantity);
            quantity.EnsureWithinStock(product.Stock);

            await carts.SetQuantityAsync(request.CartId,request.ProductId,quantity);
            return true;
        }
    }
}
