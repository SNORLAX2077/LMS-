using static BCrypt.Net.BCrypt;
using LMSBackend.Data;
using LMSBackend.DTOs;
using LMSBackend.Models;
using LMSBackend.Helpers;
using Microsoft.EntityFrameworkCore;

namespace LMSBackend.Services
{
    public class AuthService : IUserService
    {
        private readonly AppDbContext _context;

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User> RegisterUser(UserDto userDto)
        {
            var user = new User
            {
                Username = userDto.Username,
                Email = userDto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(userDto.Password),
                Role = "User"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<string?> AuthenticateUser(LoginDto loginDto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
                return null;

            return JwtHelper.GenerateToken(user!);
            ;
        }
    }
}
