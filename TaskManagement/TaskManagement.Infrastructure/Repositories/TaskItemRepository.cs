using Microsoft.EntityFrameworkCore;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Repositories;

namespace TaskManagement.Infrastructure.Repositories;

public class TaskItemRepository : ITaskItemRepository
{
    readonly TaskManagementDbContext _context;

    public TaskItemRepository(TaskManagementDbContext context)
    {
        _context = context;
    }

    public async Task<List<TaskItem>> GetAllAsync()
    {
        return await _context.Tasks
            .Where(t => !t.IsDeleted)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<Guid> CreateAsync(TaskItem task)
    {
        await _context.Tasks.AddAsync(task);
        await _context.SaveChangesAsync();

        return task.Id;
    }

    public async Task ToggleStatusAsync(Guid id)
    {
        var task = await _context.Tasks
            .SingleOrDefaultAsync(t => t.Id == id && !t.IsDeleted);

        if (task is null)
        {
            throw new InvalidOperationException($"Task with ID {id} not found.");
        }

        task.IsDone = !task.IsDone;

        await _context.SaveChangesAsync();
    }
}