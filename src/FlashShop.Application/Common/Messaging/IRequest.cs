using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace FlashShop.Application.Common.Messaging
{ 
    public interface IQuery<TResponse> : IRequest<TResponse>;
    public interface ICommand<TResponse> : IRequest<TResponse>;
}
