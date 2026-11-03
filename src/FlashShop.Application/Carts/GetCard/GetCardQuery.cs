using FlashShop.Application.Common.Messaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Carts.GetCard
{
    public sealed record  GetCardQuery(Guid CartId) : IQuery<CartDto>
    {
    }
}
