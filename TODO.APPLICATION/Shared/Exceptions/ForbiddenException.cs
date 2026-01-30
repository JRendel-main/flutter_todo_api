using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Todo.Application.Shared.Exceptions
{
    public class ForbiddenException : BaseException
    {
        public ForbiddenException(string message = "You do not have permission to perform this operation.")
            : base(message, "FORBIDDEN", 403)
        {
        }
    }
}