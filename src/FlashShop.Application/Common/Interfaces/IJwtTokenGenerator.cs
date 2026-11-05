using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Common.Interfaces
{
    public sealed record AccessToken(string Token, DateTime ExpiresAt);
    public interface IJwtTokenGenerator
    {
        AccessToken Generate(int userId, string email);
    }
}
