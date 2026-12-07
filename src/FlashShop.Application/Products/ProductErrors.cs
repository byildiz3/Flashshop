using FlashShop.Application.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Products
{
    public static class ProductErrors
    {
        public static readonly Error NotFound = new Error("Product.NotFound", "Ürün bulunamadı");
    }
}
