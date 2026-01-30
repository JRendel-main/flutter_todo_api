using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Todo.Application.Shared.Response
{
    public class SuccessResponse<T> : Response
    {
        public SuccessResponse(T data)
        {
            Data = data;
            Message = "Success";
            StatusCode = 200;
        }

        public SuccessResponse(List<object> response)
        {
            Response = response;
            StatusCode = 200;
        }

        public T Data { get; set; }
        public List<object> Response { get; }
    }

    public class CreatedResponse<T> : Response
    {
        public CreatedResponse(T data)
        {
            Data = data;
            Message = "Success";
            StatusCode = 201;
        }

        public CreatedResponse(List<object> response)
        {
            Response = response;
            StatusCode = 201;
        }
        public T Data { get; set; }
        public List<object> Response { get; }
    }

    public class AcceptedResponse(string message = "Your request has been accepted for processing.") : Response(message, 202)
    {
    }

    public class NoContentResponse(string message = "Request processed successfully; no content to return.") : Response(message, 204)
    {
    }
    public class DeletedResponse : Response
    {
        public DeletedResponse(int deletedId, string message = "Record deleted successfully") : base(message, 200)
        {
            DeletedId = deletedId;
        }

        public int DeletedId { get; }
    }
}