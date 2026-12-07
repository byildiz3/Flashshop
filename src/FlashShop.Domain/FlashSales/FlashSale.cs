using FlashShop.Domain.Catalog;
using FlashShop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Domain.FlashSales
{
    public sealed class FlashSale
    {
        public int Id { get; private set; }
        public int ProductId { get; private set; }
        public decimal SalePrice { get; private set; }
        public int TotalQuantity { get; private set; }
        public int SoldQuantity { get; private set; }
        public DateTimeOffset StartsAt { get; private set; }
        public DateTimeOffset EndsAt { get; private set; }
        private FlashSale() { }

        public static FlashSale Create(Product product,decimal salePrice,int quantity,DateTimeOffset startsAt,DateTimeOffset endsAt,DateTimeOffset now)
        {
            if (salePrice <= 0 || salePrice >= product.Price)
                throw new DomainException("Kampanya fiyatı sıfırdan büyük ve ürünün normal fiyatından düşük olmalı");

            if (quantity <= 0)
                throw new DomainException("Kampanya adedi sıfırdan büyük olmalı");

            if (endsAt <= startsAt)
                throw new DomainException("Kampanyanın bitiş zamanı başlangıç zamanından sonra olmalı");

            if (endsAt <= now)
                throw new DomainException("Geçmişte biten bir kampanya oluşturulamaz");

            return new FlashSale
            {
                ProductId = product.Id,
                SalePrice = salePrice,
                EndsAt = endsAt.ToUniversalTime(),
                SoldQuantity = 0,
                StartsAt = startsAt.ToUniversalTime(),
                TotalQuantity = quantity
            };
        }

        public static bool IsWithinWindow(DateTimeOffset startsAt, DateTimeOffset endsAt, DateTimeOffset now) =>
            now >= startsAt && now < endsAt;

        public bool IsActive(DateTimeOffset now) => IsWithinWindow(StartsAt, EndsAt, now);
    }
}
