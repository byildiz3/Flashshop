using FlashShop.Application.Common.Messaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Products.GetProductById
{
    public sealed record GetProductByIdQuery(int Id) : IQuery<ProductDto?>;
     
}
