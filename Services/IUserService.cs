using LMSBackend.DTOs;
using LMSBackend.Models;

namespace LMSBackend.Services
{
    public interface IUserService
    {
        Task<User> RegisterUser(UserDto userDto);
        Task<string?> AuthenticateUser(LoginDto loginDto);

    }
}

