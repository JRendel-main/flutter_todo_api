using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Todo.Application.Shared.Response;
using Todo.Persistence.Context;

namespace TODO.APPLICATION.Todo.Commands.Delete
{
    public class Command : IRequest<Response>
    {
        public required Guid Id { get; set; }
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

        public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var entity = await _context.TodoItems.FindAsync(request.Id, cancellationToken);
                if (entity is null)
                    return new BadRequestResponse("Todo not found");

                if (entity.UserId != request.UserId)
                    return new BadRequestResponse("You are not authorized to delete this item");
                _context.TodoItems.Remove(entity);
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return new SuccessResponse<Guid>(entity.Id);
            } catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new BadRequestResponse(ex.GetBaseException().Message);
            }
        }
    }
}
