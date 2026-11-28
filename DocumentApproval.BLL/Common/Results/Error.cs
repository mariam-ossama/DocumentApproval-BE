using System;
using System.Collections.Generic;
using System.Text;

namespace DocumentApproval.BLL.Common.Results
{
    public sealed record Error(string Code, string Message, ErrorType Type)
    {
        public static readonly Error None = new(string.Empty,string.Empty,ErrorType.None);
        public static Error Validation(string code,string message)
            => new Error(code,message, ErrorType.Validation);
        public static Error Unauthorized(string code,string message)
            => new Error(code,message,ErrorType.Unauthorized);

        public static Error Forbidden(string code,string message)
            => new Error(code,message,ErrorType.Forbidden);
        public static Error NotFound(string code,string message)
            => new Error(code,message,ErrorType.NotFound);
        public static Error Conflict(string code,string message)
            => new Error(code,message,ErrorType.Conflict);
        public static Error Failure(string code,string message)
            => new Error(code,message,ErrorType.Failure);
    }
}
