using AutoMapper;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs.Auth;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Auth;
using LibraryManagementSystem.Services.Email;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;

namespace LibraryManagementSystem.Tests.Services
{
    [TestFixture]
    public class AuthServiceTests
    {
        private AppDbContext _context;
        private Mock<IMapper> _mapperMock;
        private Mock<IEmailService> _emailServiceMock;
        private IConfiguration _configuration;
        private AuthService _authService;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);

            _mapperMock = new Mock<IMapper>();
            _emailServiceMock = new Mock<IEmailService>();

            var settings = new Dictionary<string, string?>
            {
                {"Jwt:Key","ThisIsAVerySecretKeyForTesting123456"},
                {"Jwt:Issuer","TestIssuer"},
                {"Jwt:Audience","TestAudience"},
                {"Jwt:ExpiryMinutes","60"}
            };

            _configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();

            _authService = new AuthService(
                _context,
                _configuration,
                _mapperMock.Object,
                _emailServiceMock.Object);
        }

        [Test]
        public async Task RegisterAsync_ShouldRegisterUser()
        {
            var role = new Role
            {
                RoleId = 1,
                RoleName = "User"
            };

            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            var dto = new RegisterDto
            {
                Name = "Shobi",
                Email = "shobi@gmail.com",
                Password = "Password123"
            };

            _mapperMock
                .Setup(m => m.Map<User>(It.IsAny<RegisterDto>()))
                .Returns(new User
                {
                    Name = dto.Name,
                    Email = dto.Email
                });

            var result = await _authService.RegisterAsync(dto);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Email, Is.EqualTo(dto.Email));
        }

        [Test]
        public async Task LoginAsync_ShouldReturnToken()
        {
            var role = new Role
            {
                RoleId = 1,
                RoleName = "User"
            };

            var user = new User
            {
                UserId = 1,
                Name = "Shobi",
                Email = "shobi@gmail.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123"),
                Role = role,
                RoleId = 1
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var dto = new LoginDto
            {
                Email = "shobi@gmail.com",
                Password = "Password123"
            };

            var result = await _authService.LoginAsync(dto);

            Assert.That(result.Token, Is.Not.Null);
        }

        [TearDown]
        public void TearDown()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}