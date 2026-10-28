using FlashShop.Application.Common.Messaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Products.GetProducts
{
    public sealed record GetProductsQuery(int? CategoryId, int Page = 1, int PageSize = 20) : IQuery<List<ProductDto>>;
    
}
