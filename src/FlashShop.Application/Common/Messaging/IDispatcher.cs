using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Common.Messaging
{
    public interface IDispatcher
    {
        Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
    }
}
