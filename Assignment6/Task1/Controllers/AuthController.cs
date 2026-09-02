using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using Task1.DTOs.Auth;
using Task1.Models;
using Task1.Services;

namespace Task1.Controllers
{
    [ApiController]
    [Route("api/Auth")]
    public class AuthController : ControllerBase

    {
        private readonly IUserService _userService;
        private readonly IJwtService _jwtService;

        public AuthController(IUserService userService, IJwtService jwtService)
        {
            _userService = userService;
            _jwtService = jwtService;
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login(LoginRequestDTO request)
        {
            var user = await _userService.GetByEmail(request.Email);

            if (user == null ||
                !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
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
        public async Task<IActionResult> Register(RegisterRequestDTO request)
        {
            var existingUser = await _userService.GetByEmail(request.Email);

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
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                Role = "User"
            };

            await _userService.CreateUser(user);

            return Ok(new
            {
                message = "User registered successfully."
            });
        }



        }
    }

