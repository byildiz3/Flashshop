using FlashShop.Application.Common.Caching;
using FlashShop.Application.Common.Messaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Products.GetProducts
{
    public sealed record GetProductsQuery(int? CategoryId, int Page = 1, int PageSize = 20) : ICacheableQuery<List<ProductDto>>
    {
        public int NormalizedPage => Math.Max(Page, 1);
        public int NormalizedPageSize => Math.Clamp(PageSize, 1, 100);
        public string CacheGroup => ProductCacheKeys.ListGroup;
        public string CacheKey => $"cat={CategoryId?.ToString() ?? "all"}:page={NormalizedPage}:size={NormalizedPageSize}";

        public TimeSpan Expiration => TimeSpan.FromMinutes(5);
    }

}
