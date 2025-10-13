using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Infrastructure.Repositories;

public class TaskItemRepo(
    AppDbContext _context,
    ILogger<TaskItemRepo> _logger) : ITaskItemRepo
{
    private readonly AppDbContext context = _context;
    private readonly ILogger<TaskItemRepo> logger = _logger;

    public async Task<TaskItem> AddAsync(TaskItem taskItem, CancellationToken cancellationToken)
    {
        try
        {
            await context.TaskItems.AddAsync(taskItem, cancellationToken);
            await context.SaveChangesAsync();

            return taskItem;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occured while adding taskItem with id: {TaskItemId}", taskItem.Id);
            throw;
        }
    }

    public async Task<TaskItem> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var taskItem = await context.TaskItems.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

            if (taskItem is null)
            {
                logger.LogError("Attempted to delete non-existing taskItem with id: {TaskItemId}", id);
                return null!;
            }

            context.TaskItems.Remove(taskItem);
            await context.SaveChangesAsync();

            return taskItem;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occured while deleting taskItem with id: {TaskItemId}", id);
            throw;
        }
    }

    public async Task<List<TaskItem>> GetAllAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await context.TaskItems.AsNoTracking().ToListAsync(cancellationToken: cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occured while receiving taskItems");
            throw;
        }
    }

    public async Task<TaskItem> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var taskItem = await context.TaskItems
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

            if (taskItem is null)
            {
                logger.LogError("Attempted to update null-reference taskItem with id: {TaskItemId}", id);
                return null!;
            }

            return taskItem;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occured while receiving taskItem: {TaskItemId}", id);
            throw;
        }
    }

    public async Task<TaskItem> UpdateAsync(TaskItem taskItem, CancellationToken cancellationToken)
    {
        try
        {
            context.TaskItems.Update(taskItem);
            await context.SaveChangesAsync(cancellationToken);

            return taskItem;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occured while updating taskItem: {TaskItemId}", taskItem.Id);
            throw;
        }
    }
}