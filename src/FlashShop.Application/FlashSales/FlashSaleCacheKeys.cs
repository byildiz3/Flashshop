using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.FlashSales
{
    public static class FlashSaleCacheKeys
    {
        public static string Detail(int saleId) => $"flashsales:detail:{saleId}";
    }
}
