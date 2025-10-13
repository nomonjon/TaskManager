using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Data;

namespace TaskManager.Infrastructure.Repositories;

public class UserRepo(
    AppDbContext _context,
    ILogger<UserRepo> _logger) : IUserRepo
{
    private readonly AppDbContext context = _context;
    private readonly ILogger<UserRepo> logger = _logger;


    public async Task<User> AddAsync(User user, CancellationToken cancellationToken)
    {
        try
        {
            await context.Users.AddAsync(user, cancellationToken);
            await context.SaveChangesAsync();

            return user;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occured while adding user: {user}", user.Id);
            throw;
        }
    }

    public async Task<User> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

            if (user is null)
                return null!;

            context.Users.Remove(user);
            await context.SaveChangesAsync(cancellationToken);

            return user;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occured while deleting user: {user}", id);
            throw;
        }
    }

    public async Task<List<User>> GetAllAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await context.Users.AsNoTracking().ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occured while receiving users");
            throw;
        }
    }

    public async Task<User> GetByEmailAsync(string email, CancellationToken cancellationToken)
    {
        try
        {
            var user = await context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

            if (user is null)
                return null!;

            return user;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occured while receivning user: {user}", email);
            throw;
        }
    }

    public async Task<User> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var user = await context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

            if (user is null)
                return null!;

            return user;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occured while receivning user: {user}", id);
            throw;
        }
    }

    public async Task<User> UpdateAsync(User user, CancellationToken cancellationToken)
    {
        try
        {
            context.Users.Update(user);
            await context.SaveChangesAsync(cancellationToken);

            return user;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occured while updating user: {user}", user.Id);
            throw;
        }
    }
}
