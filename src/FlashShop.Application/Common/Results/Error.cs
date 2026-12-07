using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Common.Results
{
    public sealed record Error(string Code, string Message);
}
