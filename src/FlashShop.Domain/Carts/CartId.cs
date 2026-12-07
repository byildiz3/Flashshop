using FlashShop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Domain.Carts
{
    public sealed record CartId
    {
        public string Value { get;  }
        private CartId(string value)
        {
            Value = value;
        }

        public static CartId ForGuest(Guid guestId)
        {
            if (guestId == Guid.Empty)
                throw new DomainException("Geçersiz misafir sepet kimliği");

            return new CartId($"guest:{guestId:N}");
        }

        public static CartId ForUser(int userId)
        {
            if (userId < 1)
                throw new Exception("Geçersiz kullanıcı kimliği");

            return new CartId($"user:{userId}");
        }

        public override string ToString()
        {
            return Value;
        }
    }
}
