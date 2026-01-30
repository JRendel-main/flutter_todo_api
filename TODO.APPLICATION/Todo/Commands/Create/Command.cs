using AutoMapper;
using MediatR;
using Todo.Application.Shared.Response;
using Todo.Persistence.Context;
using TODO.APPLICATION.Todo.Models;
using TODO.DOMAIN.Entities.Todo;

namespace TODO.APPLICATION.Todo.Commands.Create
{
    public class Command : IRequest<Response>
    {
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required int PriorityLevel { get; set; }
        public bool IsDone { get; set; } = false;
        public DateTime? DateDone { get; set; }
        public Guid UserId { get; set; }
    }

    public class CommandHandler : IRequestHandler<Command, Response>
    {
        private readonly TodoDbContext _context;
        private readonly IMapper _mapper;

        public CommandHandler(TodoDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<Response> Handle(Command command, CancellationToken cancellationToken)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var entity = new TodoItem
                {
                    Title = command.Title,
                    Description = command.Description,
                    PriorityLevel = command.PriorityLevel,
                    IsDone = false,
                    DateDone = (DateTime)command.DateDone,
                    UserId = command.UserId
                };

                await _context.TodoItems.AddAsync(entity, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                var response = _mapper.Map<TodoListModel>(entity);

                return new SuccessResponse<TodoListModel>(response);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new BadGatewayResponse(ex.GetBaseException().Message);
            }
        }
    }
}
