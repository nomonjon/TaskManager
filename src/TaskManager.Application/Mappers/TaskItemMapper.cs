using TaskManager.Application.DTOs;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Mappers;

public static class TaskItemMapper
{
    public static TaskItemDto ToTaskItemDto(this TaskItem taskItem)
    {
        return new()
        {
            Id = taskItem.Id,
            Title = taskItem.Title,
            Description = taskItem.Description,
            Status = taskItem.Status,
            CreatedAt = taskItem.CreatedAt,
            UpdatedAt = taskItem.UpdatedAt,
            ProjectId = taskItem.ProjectId
        };
    }

    public static TaskItem ToTaskItem(this TaskItemDto taskItem)
    {
        return new()
        {
            Id = taskItem.Id,
            Title = taskItem.Title,
            Description = taskItem.Description,
            Status = taskItem.Status,
            CreatedAt = taskItem.CreatedAt,
            UpdatedAt = taskItem.UpdatedAt,
            ProjectId = taskItem.ProjectId
        };
    }

    public static TaskItem ToTaskItem(this CreateTaskItemDto taskItem, Guid projectId, Guid userId)
    {
        return new()
        {
            Title = taskItem.Title,
            Description = taskItem.Description,
            Status = taskItem.Status,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            ProjectId = projectId,
            UserId = userId
        };
    }

    public static void ToTaskItem(this TaskItem task, UpdateTaskItemDto taskItemDto)
    {
        task.Title = taskItemDto.Title;
        task.Description = taskItemDto.Description;
        task.Status = taskItemDto.Status;
        task.UpdatedAt = DateTime.UtcNow; 
    }
}