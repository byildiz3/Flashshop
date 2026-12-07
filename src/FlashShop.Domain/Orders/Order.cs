using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Domain.Orders
{
    public sealed class Order
    {
        private readonly List<OrderItem> _items = [];
        public int Id { get; private set; }
        public int UserId { get; private set; }
        public int? FlashSaleId { get; private set; }
        public OrderStatus Status { get; private set; }
        public decimal TotalAmount { get; private set; }
        public DateTimeOffset   CreatedAt { get; private set; }


        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
        private Order()
        {
            
        }

        public static Order CreateForFlashSale(int userId,int flashSaleId,int productId,decimal salePrice,DateTimeOffset createdAd)
        {
            var order = new Order
            {
                CreatedAt = createdAd.ToUniversalTime(),
                FlashSaleId = flashSaleId,
                Status = OrderStatus.Created,
                UserId = userId,
            };
            order.AddItem(productId, salePrice, quantity: 1);
            return order;
        }

        private void AddItem(int productId,decimal unitPrice,int quantity)
        {
            _items.Add(new OrderItem(productId,unitPrice,quantity));
            TotalAmount = _items.Sum(i => i.UnitPrice * i.Quantity);
        }
    }
}
