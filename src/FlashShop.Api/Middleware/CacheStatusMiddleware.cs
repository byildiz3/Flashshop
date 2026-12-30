using FlashShop.Application.Common.Caching;

namespace FlashShop.Api.Middleware
{
    public sealed class CacheStatusMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context, CacheContext cacheContext)
        {
            context.Response.OnStarting(() =>
            {
                if (HttpMethods.IsGet(context.Request.Method) && cacheContext.Result != CacheResult.None)
                {
                    context.Response.Headers["X-Cache"] = cacheContext.Result == CacheResult.Hit ? "HIT" : "MISS";
                }
                return Task.CompletedTask;

            });
            await next(context);
        }
    }
}
/**/