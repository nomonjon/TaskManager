using TaskManager.Application.DTOs;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Mappers;

public static class ProjectMapper
{
    public static ProjectDto ToProjectDto(this Project project)
    {
        return new()
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = project.CreatedAt,
            OwnerId = project.OwnerId,
            Tasks = project.Tasks.Select(x => x.ToTaskItemDto()).ToList()
        };
    }

    public static Project ToProject(this ProjectDto project)
    {
        return new()
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = project.CreatedAt,
            OwnerId = project.OwnerId
        };
    }

    public static Project ToProject(this CreateProjectDto project, Guid userId)
    {
        return new()
        {
            Name = project.Name,
            Description = project.Description,
            CreatedAt = DateTime.UtcNow,
            OwnerId = userId
        };
    }

    public static void ToProject(this Project project, UpdateProjectDto dto)
    {

        project.Name = dto.Name;
        project.Description = dto.Description;
    }
}
