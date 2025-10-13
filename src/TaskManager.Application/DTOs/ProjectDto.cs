namespace TaskManager.Application.DTOs;

public class ProjectDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public Guid OwnerId { get; set; }
    public List<TaskItemDto> Tasks { get; set; } = [];
}

public class CreateProjectDto
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public Guid OwnerId { get; set; }

}
public class UpdateProjectDto
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;

}
