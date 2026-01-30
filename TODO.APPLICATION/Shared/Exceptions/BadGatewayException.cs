using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Todo.Application.Shared.Exceptions
{
    public class BadGatewayException: BaseException
    {
        public string ServiceName { get; }
        public string? Endpoint { get; }

        public BadGatewayException(
            string serviceName,
            string message,
            string? endpoint = null,
            Exception? innerException = null)
            : base(
                message,
                "BAD_GATEWAY",
                502,
                new Dictionary<string, object>
                {
                    ["service"] = serviceName,
                    ["endpoint"] = endpoint ?? "unknown"
                },
                innerException)
        {
            ServiceName = serviceName;
            Endpoint = endpoint;
        }
    }
}