using FlashShop.Application.Common.Messaging;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace FlashShop.Application.Carts.RemoveCartItem
{
    public sealed record RemoveCartItemCommand(Guid CartId, int ProductId) : ICommand<Unit>;
}
