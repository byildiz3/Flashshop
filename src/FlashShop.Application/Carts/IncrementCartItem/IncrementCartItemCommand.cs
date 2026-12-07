using FlashShop.Application.Common.Messaging;
using FlashShop.Domain.Carts;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace FlashShop.Application.Carts.IncrementCartItem
{
    public sealed record IncrementCartItemCommand(CartId CartId, int ProductId) : ICommand<bool>;
}
