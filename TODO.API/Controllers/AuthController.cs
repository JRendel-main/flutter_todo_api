using MediatR;
using Microsoft.AspNetCore.Mvc;
using Register = TODO.APPLICATION.Auth.Commands.Register;
using Login = TODO.APPLICATION.Auth.Commands.Login;
using Todo.API.Controllers;
using Todo.Application.Shared.Response;
namespace TODO.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IMediator mediator) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register(Register.Command command)
        {
            var result = await mediator.Send(command);
            return Ok(result);
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(Login.Command command)
        {
            var result = await mediator.Send(command);
            return ResponseResult.HandleResponse<AuthResponse>(this, result);
        }
    }
}