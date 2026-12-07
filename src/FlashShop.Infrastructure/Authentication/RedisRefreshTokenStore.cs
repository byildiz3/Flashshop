using FlashShop.Application.Common.Interfaces;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace FlashShop.Infrastructure.Authentication
{
    internal sealed class RedisRefreshTokenStore(IConnectionMultiplexer redis,IOptions<JwtOptions> options) : IRefreshTokenStore
    {
        private static string SessionKey(string sessionId) => $"auth:session:{sessionId}";
        private IDatabase Db => redis.GetDatabase();
        private string GenerateSecret() =>
            Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));
        private static string Hash(string secret) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(secret)));

        public readonly TimeSpan _lifeTime = TimeSpan.FromDays(options.Value.RefreshTokenDays);

        private static bool TryParse(string token,out string sessionId,out string secret)
        {
            sessionId = secret = string.Empty;

            var parts = token.Split('.');
            if (parts.Length != 2 || !Guid.TryParseExact(parts[0], "N", out _) || parts[1].Length == 0)
                return false;

            (sessionId, secret) = (parts[0], parts[1]);
            return true;
        }

        private const string RotateScript = """
                local data = redis.call('HMGET',KEYS[1],'userId','tokenHash')
                if not data[1] then return 0 end
                if data[2] ~= ARGV[1] then
                    redis.call('DEL',KEYS[1])
                    return -1
                end

                redis.call('HSET',KEYS[1],'tokenHash',ARGV[2])
                redis.call('EXPIRE',KEYS[1],ARGV[3])
                return tonumber(data[1])
            """;

        private RefreshToken ToRefreshToken(string sessionId, string secret) =>
                new($"{sessionId}.{secret}", DateTime.UtcNow.Add(_lifeTime));
        public async Task<RefreshToken> CreateSessionAsync(int userId)
        {
            var sessionId = Guid.NewGuid().ToString("N");
            var secret = GenerateSecret();
            var key = SessionKey(sessionId);
            var tx = Db.CreateTransaction();
            _ = tx.HashSetAsync(key, [new("userId", userId), new("tokenHash", Hash(secret))]);
            _ = tx.KeyExpireAsync(key, _lifeTime);
            await tx.ExecuteAsync();
            return ToRefreshToken(sessionId, secret);
        }

        public async Task<RotationResult> RotateAsync(string refreshToken)
        {
            if (!TryParse(refreshToken, out var sessionId, out var secret))
                return RotationResult.Invalid;
            var newSecret = GenerateSecret();
            var result = (long)await Db.ScriptEvaluateAsync(RotateScript, [SessionKey(sessionId)], [Hash(secret), Hash(newSecret), (long)_lifeTime.TotalSeconds]);
            if (result == 0) return RotationResult.Invalid;
            if (result == -1) return RotationResult.ReuseDetected;

            return RotationResult.Success((int)result, ToRefreshToken(sessionId, secret));
            
        }

    }
}
