using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Todo.Application.Shared.Exceptions
{
    public class BaseException : Exception
    {
        public string ErrorCode { get; }
        public int StatusCode { get; }
        public Dictionary<string, object>? AdditionalData { get; }

        protected BaseException(
            string message, 
            string errorCode, 
            int statusCode = 400,
            Dictionary<string, object>? additionalData = null,
            Exception? innerException = null) 
            : base(message, innerException)
        {
            ErrorCode = errorCode;
            StatusCode = statusCode;
            AdditionalData = additionalData;
        }
    }
}