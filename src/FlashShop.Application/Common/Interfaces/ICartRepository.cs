using FlashShop.Domain.Carts;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FlashShop.Application.Common.Interfaces
{
    public interface ICartRepository
    {
        Task SetQuantityAsync(CartId cartId, int productId, CartQuantity quantity);
        Task RemoveItemAsync(CartId cartId, int productId);
        Task<IReadOnlyDictionary<int, int>> GetItemAsync(CartId cartId);
        Task<int?> TryIncrementAsync(CartId cartId, int productId,int maxQuantity);
        Task<int> MergeAsync(CartId source, CartId targer, int maxQuantity);
    }
}
