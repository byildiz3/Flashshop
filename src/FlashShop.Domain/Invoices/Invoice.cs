using FlashShop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Domain.Invoices
{
    public sealed class Invoice
    {
        public int Id { get; private set; }
        public int OrderId { get; private set; }
        public string InvoiceNumber { get; private set; } = string.Empty;
        public decimal Amount { get; private set; }
        public DateTimeOffset IssuedAt { get; private set; }
        private Invoice()
        {            
        }

        public static Invoice Issue(int orderId,decimal amount,DateTimeOffset issuedAt)
        {
            if (orderId == 0) throw new DomainException("Geçersiz sipariş numarası");
            if (amount <= 0) throw new DomainException("Fatura tutarı sıfırdan büyük olmalı");

            return new Invoice
            {
                OrderId = orderId,
                Amount = amount,
                IssuedAt = issuedAt.ToUniversalTime(),
                InvoiceNumber = $"INV-{orderId:D8}"
            };
        }
        
    }

    
}
