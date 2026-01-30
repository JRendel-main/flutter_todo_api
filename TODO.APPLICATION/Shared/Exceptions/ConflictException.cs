using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Todo.Application.Shared.Exceptions
{
    public class ConflictException: BaseException
    {
        public ConflictException(string message, Dictionary<string, object>? context = null)
            : base(message, "CONFLICT", 409, context)
        {
        }
    }
}