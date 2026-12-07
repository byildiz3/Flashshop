using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Common.Interfaces
{
    public sealed record RateLimitResult(bool IsAllowed, TimeSpan RetryAfter);
    public interface IRateLimiter
    {
        Task<RateLimitResult> CheckAsync(string policy, string identity, int limit, TimeSpan window);
    }
}
