using Microsoft.AspNetCore.Mvc;
using Todo.Application.Shared.Response;

namespace Todo.API.Controllers
{
    public class ResponseResult
    {
        public static IActionResult HandleResponse<T>(ControllerBase controller, Response result)
        {
            return result switch
            {
                // 2XX Status Codes
                SuccessResponse<T> success => controller.Ok(success.Data),
                CreatedResponse<T> created => controller.Created(),
                AcceptedResponse accepted => controller.Accepted(accepted.Message),
                NoContentResponse noContent => controller.NoContent(),

                // 4XX Status Code
                BadRequestResponse badRequest => controller.StatusCode(badRequest.StatusCode, badRequest),
                UnauthorizedResponse unauthorized => controller.StatusCode(unauthorized.StatusCode, unauthorized),
                ForbiddenResponse forbidden => controller.StatusCode(forbidden.StatusCode, forbidden),
                NotFoundResponse notFound => controller.StatusCode(notFound.StatusCode, notFound),
                MethodNotAllowedResponse methodNotAllowed => controller.StatusCode(methodNotAllowed.StatusCode, methodNotAllowed),
                RequestTimeOutResponse requestTimeOut => controller.StatusCode(requestTimeOut.StatusCode, requestTimeOut),
                InvalidParameterResponse invalidParameter => controller.StatusCode(invalidParameter.StatusCode, invalidParameter),
                TooManyRequestsResponse tooManyRequests => controller.StatusCode(tooManyRequests.StatusCode, tooManyRequests),

                // 5XX Status Code
                InternalServerResponse internalServer => controller.StatusCode(internalServer.StatusCode, internalServer),
                BadGatewayResponse badGateway => controller.StatusCode(badGateway.StatusCode, badGateway),
                ServiceUnavailableResponse serviceUnavailable => controller.StatusCode(serviceUnavailable.StatusCode, serviceUnavailable),
                GatewayTimeoutResponse gatewayTimeout => controller.StatusCode(gatewayTimeout.StatusCode, gatewayTimeout),
                _ => controller.StatusCode(500, new { message = "Unexpected error occurred" })
            };
        }
    }
}