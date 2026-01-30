using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Todo.Application.Shared.Response
{
    public class BadRequestResponse(string message = "Bad request. Please verify your input and try again.") : Response(message, 400)
    {
    }
    public class UnauthorizedResponse(string message = "Authentication required. Please log in with valid credentials.") : Response(message, 401)
    {
    }
    public class ForbiddenResponse(string message = "Access denied. You do not have permission to access this resource.") : Response(message, 403)
    {
    }
    public class NotFoundResponse(string message = "Resource not found. Please check the URL or resource identifier.") : Response(message, 404)
    {
    }
    public class MethodNotAllowedResponse(string message = "The HTTP method used is not allowed for this resource.") : Response(message, 405)
    {
    }
    public class RequestTimeOutResponse(string message = "Request timed out. Please try again later.") : Response(message, 408)
    {
    }
    public class InvalidParameterResponse(string message = "The provided data is invalid and cannot be processed.") : Response(message, 422)
    {
    }
    public class TooManyRequestsResponse(string message = "Too many requests. Please slow down and try again later.") : Response(message, 429)
    {
    }
}