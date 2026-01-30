using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TODO.DOMAIN.Enums;

namespace TODO.DOMAIN.Entities.Todo
{
    public class TodoItem : BaseEntity<Guid>
    {
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required int PriorityLevel { get; set; }
        public bool IsDone { get; set; } = false;
        public DateTime DateDone { get; set; } = DateTime.MinValue;
        public Guid UserId { get; set; }
    }
}
