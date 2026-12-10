using FlashShop.Application.Common.Interfaces;
using MassTransit.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Infrastructure.Notifications
{
    internal sealed class FakeEmailSender(IOptions<FakeEmailOptions> options, ILogger<FakeEmailSender> logger) : IEmailSender
    {
        private readonly ConcurrentDictionary<string, int> _attempts = new();
        public async Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken)
        {
            await Task.Delay(TimeSpan.FromMilliseconds(500), cancellationToken);
            var attempt = _attempts.AddOrUpdate($"{to}|{subject}", 1, (_, current) => current + 1);
            if(attempt <= options.Value.FailuresBeforeSuccess)
            {
                throw new TimeoutException($"Mail sunucusu cevap vermedi (deneme {attempt})");
            }
            logger.LogInformation("Mail gönderildi {to} | {subject} | {body}", to, subject, body);
        }
    }
}
