using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Todo.Application.Shared.Exceptions
{
    public class UnauthorizedException : BaseException
    {
        public UnauthorizedException(string message = "Authentication is required to access this resource.")
            : base(message, "UNAUTHORIZED", 401)
        {
        }
    }
}