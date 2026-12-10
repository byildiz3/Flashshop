using FlashShop.Application.Common.Messaging;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace FlashShop.Application.Notifications.SendOrderConfirmationEmail
{
    public sealed record SendOrderConfirmationEmailCommand(int OrderId, int UserId, decimal TotalAmount) : ICommand<Unit>;
}
