using FlashShop.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Domain.Users
{
    public sealed class User
    {
        public int Id { get; private set; }
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }

        private User()
        {
            
        }

        public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

        public static User Create(string email,string passwordHash)
        {
            var normalized = NormalizeEmail(email);
            if (!normalized.Contains('@'))
                throw new DomainException("Geçerli bir e-posta giriniz...");

            return new User
            {
                CreatedAt = DateTime.UtcNow,
                Email = normalized,
                PasswordHash = passwordHash
            };
        }
    }
}
