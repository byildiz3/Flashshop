using FlashShop.Application.Common.Interfaces;
using FlashShop.Application.Products.GetProductById;
using FlashShop.Domain.Carts;
using FlashShop.Domain.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Carts.IncrementCartItem
{
    internal sealed class IncrementCartItemCommandHandle(ISender sender, ICartRepository carts) : IRequestHandler<IncrementCartItemCommand, bool>
    {
        public async Task<bool> Handle(IncrementCartItemCommand request, CancellationToken cancellationToken)
        {
            var products = await sender.Send(new GetProductByIdQuery(request.ProductId), cancellationToken);
            if (products == null)
                return false;

            var limit = Math.Min(CartQuantity.Max, products.Stock);
            var newQuantity = await carts.TryIncrementAsync(request.CartId, request.ProductId, limit);
            if (newQuantity == null)
            {
                throw new DomainException($"Bu üründen sepete en fazla {limit} adet eklenebilir.");
            }
            return true;
        }
    }
}
