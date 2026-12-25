using FlashShop.Application.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.FlashSales
{
    public static class FlashSaleErrors
    {
        public static readonly Error NotFound = Error.NotFound("FlashSale.NotFound", "Kampanya bulunamadı");
        public static readonly Error NotActive = Error.BusinessRule("FlashSale.NotActive", "Kampanya şu anda aktif değil");
        public static readonly Error SoldOut = Error.Conflict("FlashSale.SoldOut", "Kampanya tükendi");
        public static readonly Error OrderProcessing = Error.Conflict("FlashSale.OrderProcessing", "Siparişiniz işleniyor. Lütfen birkaç saniye sonra tekrar deneyiniz");
        public static readonly Error Unavailable = Error.Unavailable("FlashSale.Unavailable", "Kampanya bulunamıyor");
    }
}
