using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Common.Interfaces
{
    public interface ICacheService
    {
        Task<T> GetOrCreateAsync<T>(string key, Func<CancellationToken, Task<T>> factory, TimeSpan expiration, CancellationToken cancellationToken = default);
      
        Task RemoveAsync(string key);
        Task<long> GetVersionAsync(string group);
        Task<long> IncrementVersionAsync(string group);
    }
}
