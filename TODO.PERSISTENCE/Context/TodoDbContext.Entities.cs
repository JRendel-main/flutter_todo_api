using Microsoft.EntityFrameworkCore;
using TODO.DOMAIN.Entities.Todo;
using TODO.DOMAIN.Entities.User;

namespace Todo.Persistence.Context
{
    public partial class TodoDbContext
    {
        public DbSet<TodoItem> TodoItems { get; set; }
        public DbSet<User> User { get; set; }
    }
}