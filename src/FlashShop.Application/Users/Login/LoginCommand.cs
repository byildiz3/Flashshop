using FlashShop.Application.Common.Interfaces;
using FlashShop.Application.Common.Messaging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace FlashShop.Application.Users.Login
{
    public sealed record LoginCommand(string Email, string Password,Guid? GuestCartId) : ICommand<AuthTokens?>;
     
}
