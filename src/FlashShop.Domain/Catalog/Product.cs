using FlashShop.Domain.Common;

namespace FlashShop.Domain.Catalog
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get;private set; }
        public DateTime CreatedAt { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null;

        public void ChangePrice(decimal newPrice)
        {
            if (newPrice <= 0)
                throw new DomainException("Fiyat sıfırdan büyük olmalı..");

            Price=newPrice;
        }

        public void ReserveStock(int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("Ayrılacak adet sıfırdan büyük olmalı");
            if (quantity > Stock)
                throw new DomainException($"Stokta sadece {Stock} adet var");

            Stock -= quantity;
        }

    }
}
