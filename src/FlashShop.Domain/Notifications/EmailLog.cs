using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Domain.Notifications
{
    public sealed class EmailLog
    {
        public int Id { get; private set; }
        public int OrderId { get; private set; }
        public string Template { get; private set; } = string.Empty;
        public string Recipient { get; private set; } = string.Empty;
        public DateTimeOffset SentAt { get; private set; }
        private EmailLog()
        {          
        }

        public static EmailLog Record(int orderId, string template, string recipient, DateTimeOffset sentAt) =>
            new EmailLog()
            {
                OrderId = orderId,
                Template = template,
                Recipient = recipient,
                SentAt = sentAt.ToUniversalTime()
            };
    }
}
