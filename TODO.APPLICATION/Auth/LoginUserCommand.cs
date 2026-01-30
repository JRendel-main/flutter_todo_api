using MediatR;
using Microsoft.EntityFrameworkCore;
using Todo.Application.Shared.Response;
using Todo.Persistence.Context;
using TODO.APPLICATION.Shared.Security;
namespace TODO.APPLICATION.Auth.Commands.Login
{
    public class Command : IRequest<Response>
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
    public class CommandHandler(TodoDbContext context, IJwtProvider jwtProvider) : IRequestHandler<Command, Response>
    {
        public async Task<Response> Handle(Command request, CancellationToken ct)
        {
            try
            {
                var user = await context.User.FirstOrDefaultAsync(u => u.Username == request.Username, ct);
                if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                {
                    return new UnauthorizedResponse("Invalid username or password.");
                }
                var token = jwtProvider.Generate(user);
                var authData = new AuthResponse(token, user.Username);

                return new SuccessResponse<AuthResponse>(authData);
            }
            catch (Exception ex)
            {
                return new BadGatewayResponse(ex.GetBaseException().Message);
            }
        }
    }
}