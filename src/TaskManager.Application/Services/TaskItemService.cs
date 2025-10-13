using TaskManager.Application.DTOs;
using TaskManager.Application.Exceptions;
using TaskManager.Application.Interfaces;
using TaskManager.Application.Mappers;

namespace TaskManager.Application.Services;

public class TaskItemService(
    ITaskItemRepo _taskItemRepo,
    IProjectRepo _projectRepo,
    IUserRepo _userRepo,
    IAppLogger<TaskItemService> _logger)
{
    private readonly ITaskItemRepo taskItemRepo = _taskItemRepo;
    private readonly IProjectRepo projectRepo = _projectRepo;
    private readonly IUserRepo userRepo = _userRepo;
    private readonly IAppLogger<TaskItemService> logger = _logger;

    public async Task<List<TaskItemDto>> GetTaskItemsAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Retrieving all taskItems");
        try
        {
            var taskitmes = await taskItemRepo.GetAllAsync(cancellationToken);
            return taskitmes.Select(t => t.ToTaskItemDto()).ToList();
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Retrieving all taskItems was cancelled");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while retrieving taskItems");
            throw new TaskItemServiceException("Failed to retrieve taskItems. Please try again later.", ex);
        }
    }

    public async Task<TaskItemDto> GetTaskItemAsync(Guid id, CancellationToken cancellationToken)
    {
        logger.LogInformation("Retrieving taskItem with id {id}", id);
        try
        {
            var taskItem = await taskItemRepo.GetByIdAsync(id, cancellationToken);
            if (taskItem is null)
            {
                logger.LogWarning("TaskItem with id {id} not found", id);
                throw new NotFoundException("taskItem", id);
            }

            return taskItem.ToTaskItemDto();
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Retrieving taskItem with id {id} was cancelled", id);
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while retrieving taskItem with id {id}", id);
            throw new TaskItemServiceException("Failed to retrieve taskItem. Please try again later.", ex);
        }
    }

    public async Task<TaskItemDto> CreateTaskItemAsync(Guid projectId, Guid userId, CreateTaskItemDto taskItemDto, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating new taskItem in project {project}", projectId);
        try
        {
            if (await userRepo.GetByIdAsync(userId, cancellationToken) is null)
            {
                throw new NotFoundException("User", userId);
            }
            if (await projectRepo.GetByIdAsync(projectId, cancellationToken) is null)
            {
                logger.LogWarning("Project with id {id} not found", projectId);
                throw new NotFoundException("taskItem", projectId);
            }

            if (taskItemDto is null)
            {
                logger.LogWarning("TaskItem is null");
                throw new ArgumentNullException(nameof(taskItemDto), "TaskItem can not be null.");
            }

            var newTaskItem = await taskItemRepo.AddAsync(taskItemDto.ToTaskItem(projectId, userId), cancellationToken);

            return newTaskItem.ToTaskItemDto();
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Creating taskItem was cancelled");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while creating taskItem");
            throw new TaskItemServiceException("Failed to create taskItem. Please try again later.", ex);
        }
    }

    public async Task<TaskItemDto> UpdateTaskItemAsync(Guid id, UpdateTaskItemDto taskItemDto, CancellationToken cancellationToken)
    {
        logger.LogInformation("Updating taskItem with id {id}", id);
        try
        {
            var taskItem = await taskItemRepo.GetByIdAsync(id, cancellationToken);
            if (taskItem is null)
            {
                logger.LogWarning("TaskItem with id {id} not found", id);
                throw new NotFoundException("taskItem", id);
            }

            taskItem.ToTaskItem(taskItemDto);

            var updatedTaskItem = await taskItemRepo.UpdateAsync(taskItem, cancellationToken);

            return updatedTaskItem.ToTaskItemDto();
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Updating taskItem was cancelled");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while updating taskItem");
            throw new TaskItemServiceException("Failed to update taskItem. Please try again later.", ex);
        }
    }

    public async Task<TaskItemDto> DeleteTaskItemAsync(Guid id, CancellationToken cancellationToken)
    {
        logger.LogInformation("Deleting taskItem with id {id}", id);
        try
        {
            var taskItem = await taskItemRepo.DeleteAsync(id, cancellationToken);

            if (taskItem is null)
            {
                logger.LogWarning("TaskItem with id {id} not found", id);
                throw new NotFoundException("taskItem", id);
            }

            return taskItem.ToTaskItemDto();
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Deleting taskItem was cancelled");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while deleting taskItem");
            throw new TaskItemServiceException("Failed to delete taskItem. Please try again later.", ex);
        }
    }
}