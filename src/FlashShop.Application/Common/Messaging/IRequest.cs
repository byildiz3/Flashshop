using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Common.Messaging
{
    public interface IRequest<TResponse>;
    public interface IQuery<TResponse> : IRequest<TResponse>;
    public interface ICommand<TResponse> : IRequest<TResponse>;
}
