using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace FlashShop.Domain.Catalog
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<Product> Products { get; set; }
    }
}
