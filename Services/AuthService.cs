using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Server.Data;
using Server.DTOs;
using Server.Interfaces;
using Server.Models;

namespace Server.Services;

public class AuthService: IAuthService
{
    private readonly ILogger<AuthService> _logger;
    private readonly JwtService _jwtService;
    private readonly AppDbContext _dbContext;

    public AuthService(ILogger<AuthService> logger, JwtService jwtService, AppDbContext dbContext)
    {
        _logger = logger;
        _jwtService = jwtService;
        _dbContext = dbContext;
    }


    public async Task<(bool IsSuccess, string Message)> RegisterAsync(UserRegisterDto dto)
    {
        try
        {
            if (await _dbContext.Users.AnyAsync(u => u.Email == dto.Email))
            {
                return (false,"Email is already taken");
            }

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = HashPassword(dto.Password)

            };

            _dbContext.Users.Add(user);
            await _dbContext.SaveChangesAsync();
            
            return (true,"User registered successfully");
        }
        catch (Exception ex)
        
        {
           _logger.LogError(ex,"Error registering user");
           return (false, "Registeration failed due to a server error");
        }
    }

    public async  Task<(bool IsSuccess, string Message, string Token)> LoginAsync(UserLoginDto dto)
    {
        try
        {
            var user = await _dbContext.Users.SingleOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null || user.PasswordHash != HashPassword(dto.Password))
            {
                return (false,"Email or password is incorrect",null);
            }
            
            var token = _jwtService.GenerateToken(user);
            return (true,"Login successfully",token);
            
        }
        catch (Exception ex)
        {
            
            _logger.LogError(ex,"Error logining user");
            return (false,"Login failed due to a server error",null);
            
        }
    }

    private string HashPassword(string password)
    {
        using var sha = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
    
}