using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TaskManagement.Core.Entities
{
    public class TaskItem : BaseEntity
    {
        public TaskItem(string title, string description) : base()
        {
            Title = title;
            Description = description;
            IsDone = false;
        }

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsDone { get; set; }
    }
}