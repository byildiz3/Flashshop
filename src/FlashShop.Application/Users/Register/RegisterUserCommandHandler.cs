using FlashShop.Application.Common.Interfaces;
using FlashShop.Domain.Common;
using FlashShop.Domain.Users;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Users.Register
{
    internal sealed class RegisterUserCommandHandler(IAppDbContext db, IPasswordHasher passwordHasher) : IRequestHandler<RegisterUserCommand, int>
    {
        private const int MinPasswordLength = 8;
        public async Task<int> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            if (request.Password.Length < MinPasswordLength)
                throw new DomainException($"Şifre en az {MinPasswordLength} karakter olmalıdır");

            var email = User.NormalizeEmail(request.Email);
            if (await db.Users.AnyAsync(x => x.Email == email, cancellationToken))
                throw new DomainException("Bu e-posta adresi zaten kayıtlı");

            var user = User.Create(email, passwordHasher.Hash(request.Password));
            db.Users.Add(user);
            await db.SaveChangesAsync();

            return user.Id;
        }
    }
}
