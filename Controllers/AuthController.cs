using Microsoft.AspNetCore.Mvc;
using LMSBackend.DTOs;
using LMSBackend.Services;

namespace LMSBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserDto userDto)
        {
            var user = await _userService.RegisterUser(userDto);
            return Ok(user);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var token = await _userService.AuthenticateUser(loginDto);
            if (token == null) return Unauthorized();
            return Ok(new { Token = token });
        }
    }
}

