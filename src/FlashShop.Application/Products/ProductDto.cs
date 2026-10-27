using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Products
{
    public record ProductDto(int Id, string Name, decimal Price, int Stock, string Category);
    
}
