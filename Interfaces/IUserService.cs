using Server.DTOs;

namespace Server.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllUserAsync();
    Task<UserDto> GetUserByIdAsync(int userId);
    Task<UserDto>CreateUserAsync(UserDto user);
}