using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TODO.APPLICATION.Todo.Models
{
    public class TodoListModel
    {
        public Guid Id { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required int PriorityLevel { get; set; }
        public bool IsDone { get; set; } = false;
        public DateTime DateDone { get; set; } = DateTime.MinValue;
    }
}
