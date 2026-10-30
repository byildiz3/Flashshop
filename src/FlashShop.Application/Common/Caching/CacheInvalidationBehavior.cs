using FlashShop.Application.Common.Interfaces;
using FlashShop.Application.Common.Messaging;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Common.Caching
{
    public class CacheInvalidationBehavior<TRequest, TResponse>(ICacheService cache, ILogger<CacheInvalidationBehavior<TRequest, TResponse>> logger) : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var response = await next();

            if (request is ICacheInvalidatingCommand<TResponse> command)
            {
                foreach (var item in command.CacheKeysToRemove)
                {
                    await cache.RemoveAsync(item);
                    logger.LogInformation("Cache silindi: {Key}", item);
                }
                foreach (var item in command.CacheGroupsToInvalidate)
                {
                    var newVersion = await cache.IncrementVersionAsync(item);
                    logger.LogInformation("Cache grubu geçersiz kılındı {Group} => v{version}",item, newVersion);
                }
            }
            return response;
        }
    }
}
