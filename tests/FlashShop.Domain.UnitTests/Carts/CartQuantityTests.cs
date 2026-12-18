using FlashShop.Domain.Carts;
using FlashShop.Domain.Common;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Domain.UnitTests.Carts
{
    public sealed class CartQuantityTests
    {
        [Theory]
        [InlineData(1)]
        [InlineData(5)]
        [InlineData(10)]
        public void Create_WithValueInRange_ReturnsQuantityWithThatValue(int value)
        {
            var quantity = CartQuantity.Create(value);
            quantity.Value.ShouldBe(value);
        }
        [Theory]
        [InlineData(0)]
        [InlineData(11)]
        [InlineData(-1)]
        public void Create_WithValueOutRange_ThrowsDomainException(int value)
        {
            Should.Throw<DomainException>(() => CartQuantity.Create(value));
        }

        [Fact]
        public void EnsureWithinStock_WhenQuantityExceedsStock_ThrowsWithAvailableStockInMessage()
        {
            var quantity = CartQuantity.Create(5);
            
            var exception = Should.Throw<DomainException>(() => quantity.EnsureWithinStock(availableStock:3));

            exception.Message.ShouldContain("3");

        }

        [Fact]
        public void TwoQuantities_WithSameValue_AreEqual()
        {
            CartQuantity.Create(3).ShouldBe(CartQuantity.Create(3));
        }

    }
}
