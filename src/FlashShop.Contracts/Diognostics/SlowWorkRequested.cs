using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Contracts.Diognostics
{
    public sealed record SlowWorkRequested(int Index, int Count, DateTimeOffset RequestedAt);
   
}
