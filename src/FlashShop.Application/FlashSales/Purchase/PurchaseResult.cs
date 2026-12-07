using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.FlashSales.Purchase
{
    public sealed record PurchaseResult(int OrderId, bool IsNew);
    
}
