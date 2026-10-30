using FlashShop.Application.Common.Interfaces;
using FlashShop.Application.Common.Messaging;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Common.Caching
{
    internal sealed class CachingBehavior<TRequest, TResponse>(ICacheService cache, ILogger<CachingBehavior<TRequest, TResponse>> logger) : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (request is not ICacheableQuery<TResponse> cacheable)
                return await next();

            var key = await BuildKeyAsync(cacheable);

            var cached = await cache.GetAsync<TResponse>(key);
            if (cached is not null)
            {
                logger.LogInformation("-> Cache HIT: {key} (handle çağrılmadı)", key);
                return cached;

            }
            logger.LogInformation("-> Cache MISS: {key} (handle çağrıldı)", key);

            var response = await next();
            if (response is not null)
            {
                await cache.SetAsync(key, response, cacheable.Expiration);
                logger.LogInformation("-> Cache oluşturuldu: {key}", key);

            }

            return response;
        }

        private async Task<string> BuildKeyAsync(ICacheableQuery<TResponse> cacheable)
        {
            if (cacheable.CacheGroup is null)
                return cacheable.CacheKey;

            var version = await cache.GetVersionAsync(cacheable.CacheGroup);
            return $"{cacheable.CacheGroup}:v{version}:{cacheable.CacheKey}";
        }
    }
}
