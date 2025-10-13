using TaskManager.Domain.Entities;
using TaskManager.Application.Interfaces;
using TaskManager.Application.DTOs;
using TaskManager.Application.Mappers;
using TaskManager.Application.Exceptions;



namespace TaskManager.Application.Services;

public class UserService(IUserRepo _userRepo, IAppLogger<UserService> _logger)
{
    private readonly IUserRepo userRepo = _userRepo;
    private readonly IAppLogger<UserService> logger = _logger;

    public async Task<List<UserDto>> GetUsersAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Retrieving all users");

        try
        {
            var users = await userRepo.GetAllAsync(cancellationToken);
            return users.Select(u => u.ToUserDto()).ToList();
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Retrieving users was cancelled");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while retrieving users");
            throw new UserServiceException("Failed to retrieve users. Please try again later.", ex);
        }
    }

    public async Task<UserDto> GetUserAsync(Guid id, CancellationToken cancellationToken)
    {
        logger.LogInformation("Retrieving user with id {id}", id);
        try
        {
            var user = await userRepo.GetByIdAsync(id, cancellationToken);
            if (user is null)
            {
                logger.LogWarning("User with id {id} not found", id);
                throw new NotFoundException("User", id);
            }

            return user.ToUserDto();

        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Retrieving user with id {id} was cancelled", id);
            throw;
        }
        catch (NotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while retrieving user");
            throw new UserServiceException("Failed to retrieve user. Please try again later.", ex);
        }
    }

    // public async Task<UserDto> CreateUserAsync(RegisterUserDto userDto, CancellationToken cancellationToken)
    // {
    //     logger.LogInformation("Creating new user");
    //     try
    //     {
    //         if (userDto is null)
    //         {
    //             logger.LogWarning("User is null");
    //             throw new ArgumentNullException(nameof(userDto), "User cannot be null.");
    //         }

    //         var newUser = await userRepo.AddAsync(userDto.ToUser(), cancellationToken);

    //         return newUser.ToUserDto();
    //     }
    //     catch (OperationCanceledException)
    //     {
    //         logger.LogWarning("Creating user was cancelled");
    //         throw;
    //     }
    //     catch (ArgumentNullException)
    //     {
    //         throw;
    //     }
    //     catch (Exception ex)
    //     {
    //         logger.LogError(ex, "Error while creating user");
    //         throw new UserServiceException("Failed to create user. Please try again later.", ex);
    //     }
    // }

    public async Task<UserDto> UpdateUserAsync(Guid id, UpdateUserDto userDto, CancellationToken cancellationToken)
    {
        logger.LogInformation("Updating user with id {id}", id);
        try
        {
            var user = await userRepo.GetByIdAsync(id, cancellationToken);
            if (user is null)
            {
                logger.LogWarning("User with id {id} not found", id);
                throw new NotFoundException("User", id);
            }

            var updatedUser = await userRepo.UpdateAsync(userDto.ToUser(id), cancellationToken);

            return updatedUser.ToUserDto();
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Updating user was cancelled");
            throw;
        }
        catch (NotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while updating user with id {id}", id);
            throw new UserServiceException("Failed to update user. Please try again later.", ex);
        }
    }

    public async Task<UserDto> DeleteUserAsync(Guid id, CancellationToken cancellationToken)
    {
        logger.LogInformation("Deleting user with id {id}", id);
        try
        {
            var deletedUser = await userRepo.DeleteAsync(id, cancellationToken);
            if (deletedUser is null)
            {
                logger.LogWarning("User with id {Id} not found", id);
                throw new NotFoundException("User", id);
            }

            return deletedUser.ToUserDto();
        }
        catch (OperationCanceledException)
        {
            logger.LogWarning("Deleting user was cancelled");
            throw;
        }
        catch (NotFoundException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while deleting user with id {id}", id);
            throw new UserServiceException("Failed to delete user. Please try again later.", ex);
        }
    }
}
