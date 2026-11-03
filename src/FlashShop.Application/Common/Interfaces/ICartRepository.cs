using FlashShop.Domain.Carts;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Common.Interfaces
{
    public interface ICartRepository
    {
        Task SetQuantityAsync(Guid cartId, int productId, CartQuantity quantity);
        Task RemoveItemAsync(Guid cartId, int productId);
        Task<IReadOnlyDictionary<int, int>> GetItemAsync(Guid cartId);
    }
}
