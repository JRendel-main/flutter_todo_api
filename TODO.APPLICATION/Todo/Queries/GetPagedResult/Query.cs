using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Todo.Application.Shared.Models;
using Todo.Application.Shared.Response;
using Todo.Persistence.Context;
using TODO.APPLICATION.Todo.Models;

namespace TODO.APPLICATION.Todo.Queries.GetPagedResult
{
    public class Query : IRequest<Response>
    {
        public string? Search { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; } = 10;
        public Guid UserId { get; set; }
    }

    public class QueryHandler : IRequestHandler<Query, Response>
    {
        private readonly TodoDbContext _context;
        private readonly IMapper _mapper;
        private readonly IMapper _admapper;

        public QueryHandler(TodoDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<Response> Handle(Query request, CancellationToken cancellationToken)
        {
            try
            {
                var query = _context.TodoItems
                    .AsNoTracking()
                    .OrderByDescending(x => x.CreatedAt)
                    .Where(x => x.UserId == request.UserId);

                var totalTodoItems = await query.CountAsync(cancellationToken);
                var todoItemsToSkip = (request.PageNumber - 1) * request.PageSize;

                if (!string.IsNullOrEmpty(request.Search))
                    query = query.Where(x => x.Title.Contains(request.Search) || x.Description.Contains(request.Search) || x.Id.ToString().Contains(request.Search));

                var paginatedData = await query
                    .OrderByDescending(x => x.CreatedAt)
                    .Skip(todoItemsToSkip)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                var response = new PagedResult<TodoListModel>
                {
                    Items = _mapper.Map<List<TodoListModel>>(paginatedData) ?? [],
                    TotalItems = totalTodoItems,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize,
                    TotalPages = (int)Math.Ceiling((double)totalTodoItems / request.PageSize)
                };

                return new SuccessResponse<PagedResult<TodoListModel>>(response);
            } catch(Exception e)
            {
                return new BadRequestResponse(e.GetBaseException().Message);
            }
        }
    }
}
