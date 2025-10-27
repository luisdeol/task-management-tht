using TaskManagement.Application.Models;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Repositories;

namespace TaskManagement.Application.Services
{
    public class TaskItemService : ITaskItemService
    {
        readonly ITaskItemRepository _repository;
        public TaskItemService(ITaskItemRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> CreateAsync(TaskItemCreateModel model)
        {
            var task = new TaskItem(model.Title, model.Description);

            await _repository.CreateAsync(task);

            return task.Id;
        }

        public async Task<List<TaskItemModel>> GetAllAsync()
        {
            var tasks = await _repository.GetAllAsync();

            var model = tasks.Select(t => new TaskItemModel(t.Id, t.Title, t.Description,t.IsDone)).ToList();

            return model;
        }

        public async Task ToggleStatusAsync(Guid id)
        {
            await _repository.ToggleStatusAsync(id);
        }
    }
}