using FlashShop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Domain.Orders
{
    public sealed class OrderItem
    {
        public int ProductId { get; private set; }
        public decimal UnitPrice { get; private set; }
        public int Quantity { get; private set; }
        private OrderItem()
        {
                
        }

        internal OrderItem(int productId, decimal unitPrice, int quantity)
        {
            if (unitPrice <= 0) throw new DomainException("Birim fiyat sıfırdan büyük olmalı");
            if (quantity <= 0) throw new DomainException("Adet sıfırdan büyük olmalı");
            ProductId = productId;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }
    }
}
