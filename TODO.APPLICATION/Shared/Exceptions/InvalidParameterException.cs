using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Todo.Application.Shared.Exceptions
{
    public class InvalidParameterException : BaseException
    {
        
        public string RuleName { get; }

        public InvalidParameterException(string ruleName, string message)
            : base(
                message,
                "INVALID_PARAMETER",
                422,
                new Dictionary<string, object> { ["ruleName"] = ruleName })
        {
            RuleName = ruleName;
        }
    }
}