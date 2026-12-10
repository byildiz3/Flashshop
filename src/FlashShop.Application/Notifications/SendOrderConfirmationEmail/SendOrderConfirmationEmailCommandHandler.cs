using FlashShop.Application.Common.Interfaces;
using FlashShop.Domain.Notifications;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Notifications.SendOrderConfirmationEmail
{
    internal sealed class SendOrderConfirmationEmailCommandHandler(IAppDbContext db, IEmailSender emailSender, TimeProvider timeProvider, ILogger<SendOrderConfirmationEmailCommandHandler> logger) : IRequestHandler<SendOrderConfirmationEmailCommand, Unit>
    {
        private const string Template = "OrderConfirmation";
        public async Task<Unit> Handle(SendOrderConfirmationEmailCommand request, CancellationToken cancellationToken)
        {
            if (await db.EmailLogs.AnyAsync(x=>x.OrderId == request.OrderId && x.Template == Template))
            {
                logger.LogInformation("Sipariş {OrderId} için onay maili zaten gönderilmiş",request.OrderId);
                return Unit.Value;
            }

            var email = await db.Users.Where(x => x.Id == request.UserId).Select(x => x.Email).FirstOrDefaultAsync();
            if (email == null)
            {
                logger.LogWarning("Sipariş {OrderId}: Kullanıcı {UserId} bulunamadı, email gönderilemedi", request.OrderId, request.UserId);
                return Unit.Value;

            }

            await emailSender.SendAsync(to: email, subject: $"Siparişin alındı: #{request.OrderId}", body: $"Siparişin için teşekkürler: Toplam tutar {request.TotalAmount:N2}", cancellationToken);

            db.EmailLogs.Add(EmailLog.Record(request.OrderId, Template, email, timeProvider.GetUtcNow()));
            await db.SaveChangesAsync();
            return Unit.Value;
        }
    }
}
