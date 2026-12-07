using FlashShop.Application.Common.Messaging;
using FlashShop.Domain.Carts;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace FlashShop.Application.Carts.RemoveCartItem
{
    public sealed record RemoveCartItemCommand(CartId CartId, int ProductId) : ICommand<Unit>;
}
