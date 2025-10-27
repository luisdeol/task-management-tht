using TaskManagement.Application.Models;

namespace TaskManagement.Application.Services
{
    public interface ITaskItemService
    {
        Task<List<TaskItemModel>> GetAllAsync();
        Task<Guid> CreateAsync(TaskItemCreateModel model);
        Task ToggleStatusAsync(Guid id);
    }
}