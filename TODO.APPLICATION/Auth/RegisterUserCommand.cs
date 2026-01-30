using MediatR;
using Todo.Application.Shared.Response;
using Todo.Persistence.Context;
using TODO.DOMAIN.Entities.User;
namespace TODO.APPLICATION.Auth.Commands.Register
{
    public class Command : IRequest<Response>
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
    public class CommandHandler(TodoDbContext context) : IRequestHandler<Command, Response>
    {
        public async Task<Response> Handle(Command request, CancellationToken ct)
        {
            try
            {
                var user = new User
                {
                    Id = Guid.NewGuid(),
                    Username = request.Username,
                    Email = request.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
                };
                context.User.Add(user);
                await context.SaveChangesAsync(ct);
                return new CreatedResponse<string>("User registered successfully");
            }
            catch (Exception ex)
            {
                return new BadGatewayResponse(ex.GetBaseException().Message);
            }
        }
    }
}