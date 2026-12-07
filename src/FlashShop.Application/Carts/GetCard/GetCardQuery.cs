using FlashShop.Application.Common.Messaging;
using FlashShop.Domain.Carts;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Carts.GetCard
{
    public sealed record  GetCardQuery(CartId CartId) : IQuery<CartDto>
    {
    }
}
