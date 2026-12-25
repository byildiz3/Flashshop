using FlashShop.Application.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Products
{
    public static class ProductErrors
    {
        public static readonly Error NotFound = Error.NotFound("Product.NotFound", "Ürün bulunamadı");
    }
}
