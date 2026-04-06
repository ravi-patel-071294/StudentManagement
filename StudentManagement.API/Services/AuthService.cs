using StudentManagement.API.Exceptions;
using StudentManagement.API.Models;
using StudentManagement.API.Repositories.Interfaces;
using StudentManagement.API.Services.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace StudentManagement.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepo;
        private readonly ITokenService _tokenService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(IAuthRepository authRepo, ITokenService tokenService, ILogger<AuthService> logger)
        {
            _authRepo = authRepo;
            _tokenService = tokenService;
            _logger = logger;
        }

        public async Task RegisterAsync(string username, string password)
        {
            var existingUser = await _authRepo.GetUserByUsernameAsync(username);
            if (existingUser != null)
            {
                _logger.LogWarning("User already exists: {Username}", username);
                throw new Exception("User already exists");
            }

            var user = new User
            {
                Name = username,
                PasswordHash = HashPassword(password)
            };

            await _authRepo.AddUserAsync(user);
            await _authRepo.SaveChangesAsync();
            _logger.LogInformation("User registered: {Username}", username);
        }

        public async Task<string> LoginAsync(string username, string password)
        {
            var user = await _authRepo.GetUserByUsernameAsync(username);
            if (user == null)
            {
                _logger.LogWarning("Login failed: User not found {Username}", username);
                throw new NotFoundException("User not found");
            }

            if (user.PasswordHash != HashPassword(password))
            {
                _logger.LogWarning("Invalid password for user {Username}", username);
                throw new Exception("Invalid password");
            }

            _logger.LogInformation("User logged in: {Username}", username);
            return _tokenService.GenerateToken(username);
        }

        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(password)));
        }
    }
}
