using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces;

public interface IUserRepo
{
    Task<List<User>> GetAllAsync(CancellationToken cancellationToken);
    Task<User> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<User> GetByEmailAsync(string email, CancellationToken cancellationToken);
    Task<User> AddAsync(User user, CancellationToken cancellationToken);
    Task<User> UpdateAsync(User user, CancellationToken cancellationToken);
    Task<User> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
