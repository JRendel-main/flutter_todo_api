using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Todo.Application.Shared.Response
{
    public class ServerErrorResponse(string message = "An unexpected error occurred.") : Response(message, 500)
    {
    }
    public class InternalServerResponse(string message = "Bad request. Please verify your input and try again.") : Response(message, 500)
    {
    }
    public class BadGatewayResponse(string message = "Bad Gateway. Please log in with valid credentials.") : Response(message, 502)
    {
    }
    public class ServiceUnavailableResponse(string message = "Access denied. You do not have permission to access this resource.") : Response(message, 503)
    {
    }
    public class GatewayTimeoutResponse(string message = "Resource not found. Please check the URL or resource identifier.") : Response(message, 504)
    {
    }
}