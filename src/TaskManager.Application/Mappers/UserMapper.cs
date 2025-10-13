using TaskManager.Application.DTOs;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Mappers;

public static class UserMapper
{
    public static UserDto ToUserDto(this User user)
    {
        return new()
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            PasswordHash = user.PasswordHash
        };
    }
    public static User ToUser(this UserDto user)
    {
        return new()
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            PasswordHash = user.PasswordHash
        };
    }
    public static User ToUser(this RegisterUserDto user, string hashedPassword)
    {
        return new()
        {
            Name = user.Name,
            Email = user.Email,
            PasswordHash = hashedPassword
        };
    }
    public static User ToUser(this LoginUserDto user)
    {
        return new()
        {
            Email = user.Email,
            PasswordHash = user.Password
        };
    }

    public static User ToUser(this UpdateUserDto user, Guid id)
    {
        return new()
        {
            Id = id,
            Name = user.Name,
            Email = user.Email,
            PasswordHash = user.Password
        };
    }

}
