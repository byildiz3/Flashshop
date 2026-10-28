using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Common.Messaging
{
    internal sealed class Dispatcher(IServiceProvider serviceProvider) : IDispatcher
    {
        public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));

            dynamic handler = serviceProvider.GetRequiredService(handlerType);
            return handler.Handle((dynamic)request, cancellationToken);
        }
    }
}
