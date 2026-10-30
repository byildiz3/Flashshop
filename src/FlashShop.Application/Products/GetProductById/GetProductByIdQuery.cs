using FlashShop.Application.Common.Caching;
using FlashShop.Application.Common.Messaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Products.GetProductById
{
    public sealed record GetProductByIdQuery(int Id) : ICacheableQuery<ProductDto?>
    { 
        public string CacheKey => ProductCacheKeys.Detail(Id);

        public TimeSpan Expiration => TimeSpan.FromMinutes(10);

        public string? CacheGroup => null;
    }
}
