using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Contracts.Orders
{
    public sealed record OrderPlaced(int OrderId, int UserId, int? FlashSaleId, decimal TotalAmount, DateTimeOffset PlaceAt);
}
