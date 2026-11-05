using FlashShop.Application.Common.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Infrastructure.Authentication
{
    internal sealed class JwtTokenGenerator(IOptions<JwtOptions> options) : IJwtTokenGenerator
    {
        private readonly JsonWebTokenHandler handler = new JsonWebTokenHandler();
        public AccessToken Generate(int userId, string email)
        {
            var jwt = options.Value;
            var expiresAt = DateTime.UtcNow.AddMinutes(jwt.ExpiryMinutes);
            var key =jwt.CreateSigningKey();
            var descriptor = new SecurityTokenDescriptor
            {
                Issuer = jwt.Issuer,
                Audience = jwt.Audience,
                Expires = expiresAt,
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256),
                Claims = new Dictionary<string, object>
                {
                    [JwtRegisteredClaimNames.Sub] = userId.ToString(),
                    [JwtRegisteredClaimNames.Email] = email,
                    [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString()
                }
            };
            return new AccessToken(handler.CreateToken(descriptor),expiresAt);
        }
    }
}
