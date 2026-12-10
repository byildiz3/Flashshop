using FlashShop.Application.Invoices.CreateInvoice;
using FlashShop.Contracts.Orders;
using MassTransit;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Infrastructure.Messaging.Consumers
{
    public sealed class CreateInvoiceConsumer(ISender sender) : IConsumer<OrderPlaced>
    {
        public async Task Consume(ConsumeContext<OrderPlaced> context)
        {
            var message = context.Message;
            await sender.Send(new CreateInvoiceCommand(message.OrderId, message.TotalAmount), context.CancellationToken);
        }
    }
}
