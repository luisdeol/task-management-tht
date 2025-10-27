using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Repositories;

namespace TaskManagement.Infrastructure.Repositories
{
    public class TaskItemRepository : ITaskItemRepository
    {
        public Task<Guid> CreateAsync(TaskItem task)
        {
            throw new NotImplementedException();
        }

        public Task<List<TaskItem>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task ToggleStatusAsync(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}