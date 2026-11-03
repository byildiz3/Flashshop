using FlashShop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Domain.Carts
{
    public sealed record CartQuantity
    {
        public const int Min = 1;
        public const int Max = 10; 

        public int Value { get; }
        private CartQuantity(int value) => Value = value;

        public static CartQuantity Create(int value)
        {
            if (value is < Min or > Max)
                throw new DomainException($"Bu üründen en az {Min}, en fazla {Max} adet alınabilir");

            return new CartQuantity(value);
        }

        public void EnsureWithinStock(int availableStock)
        {
            if (Value > availableStock)
                throw new DomainException($"Stokta sadece {availableStock} adet var.");
        }
    }
}
