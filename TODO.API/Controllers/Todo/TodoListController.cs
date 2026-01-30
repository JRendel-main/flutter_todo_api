using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Net;
using Todo.API.Controllers;
using Todo.Application.Shared.Models;
using TODO.APPLICATION.Todo.Models;

using Queries = TODO.APPLICATION.Todo.Queries;
using Commands = TODO.APPLICATION.Todo.Commands;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace TODO.API.Controllers.Todo
{
    [Authorize]
    [ApiController]
    [Route("api/todo")]
    public class TodoListsController : BaseController
    {
        [HttpPost]
        [Description("Creates a new todo list and return a 200")]
        [ProducesResponseType(typeof(TodoListModel), (int)HttpStatusCode.Created)]
        public async Task<IActionResult> Create([FromBody] Commands.Create.Command command)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if(userId != null) command.UserId = Guid.Parse(userId);
            var result = await Mediator.Send(command);
            return ResponseResult.HandleResponse<TodoListModel>(this, result);
        }

        [HttpDelete("{id:guid}")]
        [Description("Deletes the Todo Item")]
        [ProducesResponseType(typeof(Guid), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            var command = new Commands.Delete.Command { Id = id, UserId = userId };

            var result = await Mediator.Send(command);
            return ResponseResult.HandleResponse<Guid>(this, result);
        }


        [HttpGet]
        [ApiVersion("1.0")]
        [Description("Retrieves a paginated list of items")]
        [ProducesResponseType(typeof(PagedResult<TodoListModel>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetPagedResult([FromQuery] Queries.GetPagedResult.Query query)
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value!);
            query.UserId = userId;
            var result = await Mediator.Send(query);
            return ResponseResult.HandleResponse<PagedResult<TodoListModel>>(this, result);
        }
    }
}
