using Microsoft.AspNetCore.Mvc;
using StudentManagement.API.DTOs;
using StudentManagement.API.Services.Interfaces;

namespace StudentManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST api/auth/register
        /// <summary>Create a new user account</summary>
        /// <remarks>
        /// Registers a new user. The password gets hashed before it's saved so
        /// we never store plain text. Username has to be unique.
        /// </remarks>
        /// <response code="200">Account created, good to go</response>
        /// <response code="400">That username is already taken</response>
        [HttpPost("register")]
        public async Task<IActionResult> Register(UserDto dto)
        {
            await _authService.RegisterAsync(dto.Name, dto.Password);
            return Ok(ApiResponse<object>.Success(null, "User registered successfully."));
        }

        // POST api/auth/login
        /// <summary>Login and get a token</summary>
        /// <remarks>
        /// Returns a JWT token that's valid for 2 hours. Copy the token and use it
        /// in the Authorization header like: Bearer your_token_here.
        /// In Swagger just click Authorize at the top and paste it in.
        /// </remarks>
        /// <response code="200">Login worked, token is in the response</response>
        /// <response code="404">No account found with that username</response>
        /// <response code="400">Password is wrong</response>
        [HttpPost("login")]
        public async Task<IActionResult> Login(UserDto dto)
        {
            var token = await _authService.LoginAsync(dto.Name, dto.Password);
            return Ok(ApiResponse<object>.Success(new { token }));
        }
    }
}
