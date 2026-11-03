using FlashShop.Application.Common.Messaging;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace FlashShop.Application.Carts.IncrementCartItem
{
    public sealed record IncrementCartItemCommand(Guid CartId, int ProductId) : ICommand<bool>;
}
