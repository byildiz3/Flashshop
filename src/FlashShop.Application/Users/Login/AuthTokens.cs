
using FlashShop.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Users.Login
{
    public sealed record AuthTokens(AccessToken AccessToken, FlashShop.Application.Common.Interfaces.RefreshToken RefreshToken);
}
