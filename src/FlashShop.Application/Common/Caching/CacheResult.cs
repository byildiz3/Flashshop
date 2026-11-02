using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Common.Caching
{
    public enum CacheResult
    {
        None,
        Hit,
        Miss
    }
    public sealed class CacheContext
    {
        public CacheResult Result { get; set; } = CacheResult.None;
    }
}
