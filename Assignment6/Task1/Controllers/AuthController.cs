using Microsoft.AspNetCore.Mvc;
using Task1.DTOs.Auth;
using Task1.Enums;
using Task1.Models;
using Task1.Services;

namespace Task1.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IJwtService _jwtService;

        public AuthController(
            IUserService userService,
            IJwtService jwtService)
        {
            _userService = userService;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDTO request)
        {
            var user = await _userService.Login(request);

            if (user == null ||
                !BCrypt.Net.BCrypt.Verify(
                    request.Password,
                    user.Password))
            {
                return Unauthorized(new
                {
                    message = "Invalid credentials."
                });
            }

            var token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                token
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            RegisterRequestDTO request)
        {
            var existingUser = await _userService
                .Login(new LoginRequestDTO
                {
                    Email = request.Email,
                    Password = request.Password
                });

            if (existingUser != null)
            {
                return Conflict(new
                {
                    message = "Email already exists."
                });
            }

            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(
                    request.Password),
                      Role = Role.User,
                Department = Departments.HR
            };

            await _userService.CreateUser(user);

            return Ok(new
            {
                message = "User registered successfully."
            });
        }
    }
}