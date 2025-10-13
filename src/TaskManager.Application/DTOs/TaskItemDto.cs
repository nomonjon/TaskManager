using TaskManager.Domain.Enums;

namespace TaskManager.Application.DTOs;

public class TaskItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public EStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Guid ProjectId { get; set; }
}

public class CreateTaskItemDto
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public EStatus Status { get; set; }
}

public class UpdateTaskItemDto
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public EStatus Status { get; set; }

}