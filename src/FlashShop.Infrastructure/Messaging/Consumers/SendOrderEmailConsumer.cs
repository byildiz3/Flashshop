using FlashShop.Application.Notifications.SendOrderConfirmationEmail;
using FlashShop.Contracts.Orders;
using MassTransit;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Infrastructure.Messaging.Consumers
{
    public sealed class SendOrderEmailConsumer(ISender sender) : IConsumer<OrderPlaced>
    {
        public async Task Consume(ConsumeContext<OrderPlaced> context)
        {
            var message = context.Message;
            await sender.Send(new SendOrderConfirmationEmailCommand(message.OrderId, message.UserId, message.TotalAmount), context.CancellationToken);
        }
    }
}
