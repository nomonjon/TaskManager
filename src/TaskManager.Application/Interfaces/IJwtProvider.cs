using TaskManager.Domain.Entities;

namespace TaskManager.Application.Interfaces;

public interface IJwtProvider
{
    string GenerateToken(User user);
}