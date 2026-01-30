using AutoMapper;
using TODO.APPLICATION.Todo.Models;
using TODO.DOMAIN.Entities.Todo;

namespace Todo.Application.Shared.Response;

public class TodoMappingProfile : Profile
{
    public TodoMappingProfile()
    {
        CreateMap<TodoItem, TodoListModel>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.DateDone, opt => opt.MapFrom(src => src.DateDone));
    }
}
