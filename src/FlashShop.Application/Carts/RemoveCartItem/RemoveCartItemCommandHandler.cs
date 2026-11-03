using FlashShop.Application.Common.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Carts.RemoveCartItem
{
    internal sealed class RemoveCartItemCommandHandler(ICartRepository carts) : IRequestHandler<RemoveCartItemCommand, Unit>
    {
        public async Task<Unit> Handle(RemoveCartItemCommand request, CancellationToken cancellationToken)
        {
            await carts.RemoveItemAsync(request.CartId, request.ProductId);
            return Unit.Value;
        }
    }
}
