using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Todo.Application.Shared.Exceptions
{
    public class BadRequestException : BaseException
    {
        public List<BadRequestError> Errors { get; }

        public BadRequestException(List<BadRequestError> errors)
            : base(
                "One or more validation errors occurred.",
                "BAD_REQUEST",
                400,
                new Dictionary<string, object> { ["errors"] = errors })
        {
            Errors = errors;
        }

        public BadRequestException(string field, string message)
            : this(new List<BadRequestError> { new BadRequestError(field, message) })
        {
        }
    }

    public record BadRequestError(string Field, string Message);
}