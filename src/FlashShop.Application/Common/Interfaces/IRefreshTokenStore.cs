using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Common.Interfaces
{
    public interface IRefreshTokenStore
    {
        Task<RefreshToken> CreateSessionAsync(int userId);
        Task<RotationResult> RotateAsync(string refreshToken);
        //Task RevokeSessionAsync(int userId, string refreshToken);
        //Task RevokeAllAsync(int userId);
    }

  

    public enum RotationStatus { Success,Invalid,ReuseDetected};
    public sealed record RefreshToken(string Value, DateTime ExpiresAt);
    public sealed record RotationResult(RotationStatus Status, int UserId = 0, RefreshToken? RefreshToken = null)
    {
        public static readonly RotationResult Invalid = new(RotationStatus.Invalid);
        public static readonly RotationResult ReuseDetected = new(RotationStatus.ReuseDetected);
        public static RotationResult Success(int userId, RefreshToken token) =>
            new(RotationStatus.Success, userId, token);
    }
}
