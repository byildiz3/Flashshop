using FlashShop.Application.Common.Interfaces;
using FlashShop.Domain.Carts;
using FlashShop.Domain.Users;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Users.Login
{
    internal sealed class LoginCommandHandler(IAppDbContext db, IPasswordHasher passwordHasher, IJwtTokenGenerator tokenGenerator,ICartRepository carts,IRefreshTokenStore refreshTokens,ILogger<LoginCommandHandler> logger) : IRequestHandler<LoginCommand, AuthTokens?>
    {
        public async Task<AuthTokens?> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var email = User.NormalizeEmail(request.Email);
            var user = await db.Users.AsNoTracking()
                             .FirstOrDefaultAsync(x=>x.Email == email,cancellationToken);

            if (user == null || !passwordHasher.Verify(user.PasswordHash, request.Password))
                return null;

            if (request.GuestCartId is { } guestCartId && guestCartId != Guid.Empty)
                await TryMergeGuestCartAsync(guestCartId, user.Id);

            var accessToken = tokenGenerator.Generate(user.Id, user.Email);
            var refreshToken = await refreshTokens.CreateSessionAsync(user.Id);
            return new AuthTokens(accessToken, refreshToken);
        }

        private async Task TryMergeGuestCartAsync(Guid guestCartId,int userId)
        {
            try
            {
                var mergedCount = await carts.MergeAsync(CartId.ForGuest(guestCartId), CartId.ForUser(userId), CartQuantity.Max);

                if(mergedCount > 0)
                    logger.LogInformation("Misafir sepeti birleştirildi. Kullanıcı {UserId}, ürün sayısı {Count}",userId,mergedCount);

            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogWarning("Misafir sepeti birleştirilemedi. Kullanıcı {UserId}. Bir sonraki girişte tekrar denenecek", userId);
            }
        }
    }
}
