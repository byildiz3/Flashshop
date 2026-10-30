using FlashShop.Application.Common.Caching;
using FlashShop.Application.Common.Messaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Products.UpdateProductPrice
{
    public sealed record UpdateProductPriceCommand(int ProductId, decimal NewPrice) : ICacheInvalidatingCommand<bool>
    {
        public IEnumerable<string> CacheKeysToRemove => [ProductCacheKeys.Detail(ProductId)];
        public IEnumerable<string> CacheGroupsToInvalidate => [ProductCacheKeys.ListGroup];
    }
}
