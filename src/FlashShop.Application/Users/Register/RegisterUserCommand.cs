using FlashShop.Application.Common.Messaging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace FlashShop.Application.Users.Register
{
    public sealed record RegisterUserCommand(string Email, string Password) : ICommand<int>;
}
