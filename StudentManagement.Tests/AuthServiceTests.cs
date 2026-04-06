using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using StudentManagement.API.Exceptions;
using StudentManagement.API.Models;
using StudentManagement.API.Repositories.Interfaces;
using StudentManagement.API.Services;
using StudentManagement.API.Services.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace StudentManagement.Tests
{
    [TestFixture]
    public class AuthServiceTests
    {
        private Mock<IAuthRepository> _repoMock;
        private Mock<ITokenService> _tokenMock;
        private AuthService _service;

        [SetUp]
        public void Setup()
        {
            _repoMock = new Mock<IAuthRepository>();
            _tokenMock = new Mock<ITokenService>();
            var logger = new Mock<ILogger<AuthService>>();
            _service = new AuthService(_repoMock.Object, _tokenMock.Object, logger.Object);
        }

        [Test]
        public async Task Register_ShouldSaveUser_WhenUsernameIsAvailable()
        {
            _repoMock.Setup(r => r.GetUserByUsernameAsync("newuser")).ReturnsAsync((User)null);

            await _service.RegisterAsync("newuser", "password123");

            _repoMock.Verify(r => r.AddUserAsync(It.IsAny<User>()), Times.Once);
            _repoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
        }

        [Test]
        public void Register_ShouldThrow_WhenUsernameAlreadyTaken()
        {
            _repoMock.Setup(r => r.GetUserByUsernameAsync("existing"))
                     .ReturnsAsync(new User { Name = "existing" });

            Assert.ThrowsAsync<Exception>(() => _service.RegisterAsync("existing", "password123"));
        }

        [Test]
        public async Task Login_ShouldReturnToken_WhenCredentialsAreCorrect()
        {
            var hash = Convert.ToBase64String(
                SHA256.HashData(Encoding.UTF8.GetBytes("password123")));

            _repoMock.Setup(r => r.GetUserByUsernameAsync("admin"))
                     .ReturnsAsync(new User { Name = "admin", PasswordHash = hash });
            _tokenMock.Setup(t => t.GenerateToken("admin")).Returns("jwt_token");

            var token = await _service.LoginAsync("admin", "password123");

            Assert.That(token, Is.EqualTo("jwt_token"));
        }

        [Test]
        public void Login_ShouldThrowNotFoundException_WhenUserDoesNotExist()
        {
            _repoMock.Setup(r => r.GetUserByUsernameAsync("ghost")).ReturnsAsync((User)null);

            Assert.ThrowsAsync<NotFoundException>(() => _service.LoginAsync("ghost", "pass"));
        }

        [Test]
        public void Login_ShouldThrow_WhenPasswordIsWrong()
        {
            var hash = Convert.ToBase64String(
                SHA256.HashData(Encoding.UTF8.GetBytes("correctpassword")));

            _repoMock.Setup(r => r.GetUserByUsernameAsync("admin"))
                     .ReturnsAsync(new User { Name = "admin", PasswordHash = hash });

            Assert.ThrowsAsync<Exception>(() => _service.LoginAsync("admin", "wrongpassword"));
        }
    }
}
