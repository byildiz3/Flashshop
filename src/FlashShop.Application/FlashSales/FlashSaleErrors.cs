using FlashShop.Application.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.FlashSales
{
    public static class FlashSaleErrors
    {
        public static readonly Error NotFound = new("FlashSale.NotFound", "Kampanya bulunamadı");
        public static readonly Error NotActive = new("FlashSale.NotActive", "Kampanya şu anda aktif değil");
        public static readonly Error SoldOut = new("FlashSale.SoldOut", "Kampanya tükendi");
        public static readonly Error OrderProcessing = new("FlashSale.OrderProcessing", "Siparişiniz işleniyor. Lütfen birkaç saniye sonra tekrar deneyiniz");
        public static readonly Error Unavailable = new("FlashSale.Unavailable", "Kampanya bulunamıyor");
    }
}
