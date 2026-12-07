using FlashShop.Application.Common.Caching; 
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;
using MediatR;
using Microsoft.Extensions.DependencyInjection.Extensions;
namespace FlashShop.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
                cfg.AddOpenBehavior(typeof(CachingBehavior<,>));
                cfg.AddOpenBehavior(typeof(CacheInvalidationBehavior<,>));

            }); 
             
            services.AddScoped<CacheContext>();
            services.TryAddSingleton(TimeProvider.System); 
            return services;
        }
    }
}
