using FlashShop.Application.Common.Messaging;
using FlashShop.Application.Users.Login;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace FlashShop.Application.Users.RefreshToken
{
    public sealed record RefreshTokenCommand(string RefreshToken) : ICommand<AuthTokens?>;
   
}
