using FlashShop.Domain.FlashSales;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Domain.UnitTests.FlashSales
{
    public sealed class FlashSaleTests
    {
        private static readonly DateTimeOffset Now = new DateTimeOffset(2026, 12, 20, 9, 0, 0, TimeSpan.Zero);
        private const decimal ProductPrice = 100m;

        private static FlashSale CreateSale(decimal salePrice = 50m, int quantity = 100, DateTimeOffset? startsAt = null, DateTimeOffset? endsAt = null) =>
            FlashSale.Create(product: new Catalog.Product { Id = 1, Name = "İphone", Price = ProductPrice }, salePrice, quantity, startsAt ?? Now, endsAt ?? Now.AddHours(1), Now);


        [Fact]
        public void Create_WithValidValue_CreatesSaleWithNothingSold()
        {
            var sale = CreateSale(salePrice: 50m, quantity: 100);
            sale.ProductId.ShouldBe(1);
            sale.SalePrice.ShouldBe(50m);
            sale.TotalQuantity.ShouldBe(100);
            sale.SoldQuantity.ShouldBe(0);
        }
    }
}
