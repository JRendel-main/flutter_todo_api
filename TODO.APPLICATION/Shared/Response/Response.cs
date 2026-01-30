using System.Text.Json.Serialization;

namespace Todo.Application.Shared.Response
{
    public abstract class Response
    {
        protected Response(string message = null, int statusCode = 200)
        {
            Message = message;
            StatusCode = statusCode;
        }
        public string Message { get; set; }
        
        [JsonIgnore]
        public int StatusCode { get; set; }

    }
}