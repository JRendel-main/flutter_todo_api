namespace Todo.Application.Shared.Response
{
    public class AuthResponse(string token, string username) : Response("Success", 200)
    {
        public string Token { get; set; } = token;
        public string Username { get; set; } = username;
    }
}