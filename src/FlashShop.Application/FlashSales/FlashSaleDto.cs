using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.FlashSales
{
    public sealed record FlashSaleDto(int Id, int ProductId, decimal SalePrice, DateTimeOffset StartsAt, DateTimeOffset EndsAt);
    
}
