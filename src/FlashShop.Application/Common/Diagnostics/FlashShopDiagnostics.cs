using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace FlashShop.Application.Common.Diagnostics
{
    public static class FlashShopDiagnostics
    {
        public const string ActivitySourceName = "FlashShop";
        public static readonly ActivitySource ActivitySource = new(ActivitySourceName);
    }
}
