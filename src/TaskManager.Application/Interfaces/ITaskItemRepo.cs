using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces;

public interface ITaskItemRepo
{
    Task<List<TaskItem>> GetAllAsync(CancellationToken cancellationToken);
    Task<TaskItem> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<TaskItem> AddAsync(TaskItem taskItem, CancellationToken cancellationToken);
    Task<TaskItem> UpdateAsync(TaskItem taskItem, CancellationToken cancellationToken);
    Task<TaskItem> DeleteAsync(Guid id, CancellationToken cancellationToken);
}