using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Products
{
    internal static class ProductCacheKeys
    {
        public const string ListGroup = "products:list";
        public static string Detail(int productId) => $"products:detail:{productId}";
    }
}
