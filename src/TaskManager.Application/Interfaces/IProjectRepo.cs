using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces;

public interface IProjectRepo
{
    Task<List<Project>> GetAllAsync(CancellationToken cancellationToken);
    Task<Project> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Project> AddAsync(Guid userId, Project project, CancellationToken cancellationToken);
    Task<Project> UpdateAsync(Project project, CancellationToken cancellationToken);
    Task<Project> DeleteAsync(Guid id, CancellationToken cancellationToken);
}