using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Common.Interfaces
{
    public interface IDistributedLock
    {
        Task<IAsyncDisposable?> TryAcquireAsync(string resource, TimeSpan expiry);
    }
}
