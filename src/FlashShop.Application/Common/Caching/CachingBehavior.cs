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

            var cached = await cache.GetAsync<TResponse>(cacheable.CacheKey);
            if (cached is not null)
            {
                logger.LogInformation("-> Cache HIT: {key} (handle çağrılmadı)", cacheable.CacheKey);
                return cached;

            }
            logger.LogInformation("-> Cache MISS: {key} (handle çağrıldı)", cacheable.CacheKey);

            var response = await next();
            if (response is not null)
            { 
                await cache.SetAsync(cacheable.CacheKey, response, cacheable.Expiration);
                logger.LogInformation("-> Cache oluşturuldu: {key}", cacheable.CacheKey);

            }

            return response;
        }
    }
}
