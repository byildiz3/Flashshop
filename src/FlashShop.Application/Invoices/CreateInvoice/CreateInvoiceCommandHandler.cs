using FlashShop.Application.Common.Interfaces;
using FlashShop.Domain.Invoices;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Invoices.CreateInvoice
{
    internal sealed class CreateInvoiceCommandHandler(IAppDbContext db, TimeProvider timeProvider, ILogger<CreateInvoiceCommandHandler> logger) : IRequestHandler<CreateInvoiceCommand, Unit>
    {
        public async Task<Unit> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
        {
            if (await db.Invoices.AnyAsync(x=>x.OrderId == request.OrderId, cancellationToken))
            {
                logger.LogInformation("Sipariş {OrderId} için fatura zaten kesilmiş. Mesaj tekrar geldi ve atlandı", request.OrderId);
                return Unit.Value;
            }

            await Task.Delay(TimeSpan.FromSeconds(1.5), cancellationToken);

            var invoice = Invoice.Issue(request.OrderId, request.Amount, timeProvider.GetUtcNow());
            db.Invoices.Add(invoice);
            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Sipariş {OrderId} için {InvoiceNumber} numaralı fatura kesildi", request.OrderId,invoice.InvoiceNumber);
            return Unit.Value;
        }
    }
}
