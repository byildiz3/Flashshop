using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace FlashShop.Application.Carts
{
    public sealed record CartItemDto(int ProductId, string Name, decimal UnitPrice, int Quantity, decimal lineTotal);

    public sealed record CartDto  (IReadOnlyList<CartItemDto> Items,int TotalQuantity, decimal TotalPrice)
    {
        public static CartDto Empty { get; } = new([], 0, 0);
    }
}
