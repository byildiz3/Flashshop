using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Common.Results
{
    public enum ErrorType
    {
        Failure = 0,
        NotFound = 1,
        Conflict = 2,
        BusinessRule = 3,
        Unavailable = 5
    }
}
