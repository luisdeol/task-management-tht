using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TaskManagement.Application.Models
{
    public class TaskItemModel
    {
        public TaskItemModel(Guid id, string title, string description, bool isDone)
        {
            Id = id;
            Title = title;
            Description = description;
            IsDone = isDone;
        }

        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsDone { get; set; }
    }
}