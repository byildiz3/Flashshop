using FlashShop.Application.Common.Messaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Common.Caching
{
    public interface ICacheableQuery<TResponse>:IQuery<TResponse>
    {
        string CacheKey { get; }
        TimeSpan Expiration { get; }
        string? CacheGroup { get; }
    }
}
