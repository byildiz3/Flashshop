using FlashShop.Application.Common.Messaging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace FlashShop.Application.Carts.SetCartItemQuantity
{
    public sealed record SetCartItemQuantityCommand(Guid CartId, int ProductId, int Quantity) : ICommand<bool>;
}
