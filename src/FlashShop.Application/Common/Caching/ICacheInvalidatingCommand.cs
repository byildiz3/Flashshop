using FlashShop.Application.Common.Messaging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace FlashShop.Application.Common.Caching
{
    public interface ICacheInvalidatingCommand<TResponse> : ICommand<TResponse>
    {
        IEnumerable<string> CacheKeysToRemove { get; }
        IEnumerable<string> CacheGroupsToInvalidate => [];
    }
}
