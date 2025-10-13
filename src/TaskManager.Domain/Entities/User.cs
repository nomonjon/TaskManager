namespace TaskManager.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;

    public List<Project> Projects { get; set; } = [];
    public List<TaskItem> Tasks { get; set; } = [];
}