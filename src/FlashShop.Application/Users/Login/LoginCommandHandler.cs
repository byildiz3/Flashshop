using FlashShop.Application.Common.Interfaces;
using FlashShop.Domain.Users;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Users.Login
{
    internal sealed class LoginCommandHandler(IAppDbContext db, IPasswordHasher passwordHasher, IJwtTokenGenerator tokenGenerator) : IRequestHandler<LoginCommand, AccessToken?>
    {
        public async Task<AccessToken?> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var email = User.NormalizeEmail(request.Email);
            var user = await db.Users.AsNoTracking()
                             .FirstOrDefaultAsync(x=>x.Email == email,cancellationToken);

            if (user == null || !passwordHasher.Verify(user.PasswordHash, request.Password))
                return null;

            return tokenGenerator.Generate(user.Id, user.Email);
        }
    }
}
