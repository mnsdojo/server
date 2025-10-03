using Server.DTOs;

namespace Server.Interfaces;

public interface IAuthService
{
    Task<(bool IsSuccess, string Message)> RegisterAsync(UserRegisterDto dto);
    Task<(bool IsSuccess, string Message,string Token)> LoginAsync(UserLoginDto dto);
}