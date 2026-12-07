using FlashShop.Application.Common.Interfaces;
using FlashShop.Application.Users.Login;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Users.RefreshToken
{
    internal sealed class RefreshTokenCommandHandler(IAppDbContext db,IRefreshTokenStore refreshTokenStore,IJwtTokenGenerator tokenGenerator,ILogger<RefreshTokenCommandHandler> logger) : IRequestHandler<RefreshTokenCommand, AuthTokens?>
    {
        public async Task<AuthTokens?> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
        {
            var result = await refreshTokenStore.RotateAsync(request.RefreshToken);
            if(result.Status == RotationStatus.ReuseDetected)
            {
                logger.LogWarning($"Kullanılmış bir refresh token tekrar gönderildi, session iptal edildi. Token çalınmış olabilir. TOKEN ====> {request.RefreshToken}");
                return null;
            }

            if (result.Status != RotationStatus.Success)
                return null;

            var user = await db.Users.FindAsync([result.UserId], cancellationToken);
            if (user == null)
                return null;

            var accessToken = tokenGenerator.Generate(user.Id, user.Email);
            return new AuthTokens(accessToken, result.RefreshToken!);
        }
    }
}
