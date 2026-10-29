using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace FlashShop.Application.Common.Messaging
{
    internal sealed class Dispatcher(IServiceProvider serviceProvider) : IDispatcher
    {
        private static readonly MethodInfo SendCoreMethod = typeof(Dispatcher).GetMethod(nameof(SendCore),BindingFlags.NonPublic | BindingFlags.Instance);
        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        { 
            var method = SendCoreMethod.MakeGenericMethod(request.GetType(), typeof(TResponse));
            return (Task<TResponse>)method.Invoke(this, [request, cancellationToken]);
           
        }

        private async Task<TResponse> SendCore<TRequest, TResponse>(TRequest request, CancellationToken cancellationToken = default) where TRequest : IRequest<TResponse> 
        {
            var handler = serviceProvider.GetRequiredService<IRequestHandler<TRequest, TResponse>>();
            var behaviors = serviceProvider.GetServices<IPipelineBehavior<TRequest,TResponse>>();
            RequestHandlerDelegate<TResponse> pipeline = () => handler.Handle(request,cancellationToken);
            foreach (var behavior in behaviors.Reverse())
            {
                var next = pipeline;
                pipeline = () => behavior.Handle(request,next,cancellationToken);
            }
            return await pipeline();
        }
    }
}
