using FlashShop.Application.Common.Messaging;
using FlashShop.Domain.Carts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace FlashShop.Application.Carts.SetCartItemQuantity
{
    public sealed record SetCartItemQuantityCommand(CartId CartId, int ProductId, int Quantity) : ICommand<bool>;
}
