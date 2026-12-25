using System;
using System.Collections.Generic;
using System.Text;

namespace FlashShop.Application.Common.Results
{
    public sealed record Error(string Code, string Message,ErrorType Type = ErrorType.Failure)
    {
        public static Error NotFound(string code, string message) => new(code, message, ErrorType.NotFound);
        public static Error Conflict(string code, string message) => new(code, message, ErrorType.Conflict);
        public static Error BusinessRule(string code, string message) => new(code, message, ErrorType.BusinessRule);
        public static Error Unavailable(string code, string message) => new(code, message, ErrorType.Unavailable);
        public static Error Failure(string code, string message) => new(code, message, ErrorType.Failure); 
    }
}
