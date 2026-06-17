using LibraryManagementSystem.Controllers;
using LibraryManagementSystem.DTOs.Users;
using LibraryManagementSystem.Services.Users;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace LibraryManagementSystem.Tests.Controllers
{
    [TestFixture]
    public class UserControllerTests
    {
        private Mock<IUserService> _userServiceMock;
        private UsersController _controller;

        [SetUp]
        public void Setup()
        {
            _userServiceMock = new Mock<IUserService>();
            _controller = new UsersController(_userServiceMock.Object);
        }

        [Test]
        public async Task GetUserById_ShouldReturnOkResult()
        {
            var user = new UserResponseDto
            {
                UserId = 1,
                Name = "Shobi",
                Email = "shobi@gmail.com"
            };

            _userServiceMock
                .Setup(x => x.GetUserByIdAsync(1))
                .ReturnsAsync(user);

            var result = await _controller.GetUserById(1);

            var okResult = result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult!.StatusCode, Is.EqualTo(200));
        }

        [Test]
        public async Task UpdateUser_ShouldReturnOkResult()
        {
            var updateDto = new UpdateUserDto
            {
                Name = "Updated User"
            };

            var response = new UserResponseDto
            {
                UserId = 1,
                Name = "Updated User"
            };

            _userServiceMock
                .Setup(x => x.UpdateUserAsync(1, updateDto))
                .ReturnsAsync(response);

            var result = await _controller.UpdateUser(1, updateDto);

            var okResult = result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult!.StatusCode, Is.EqualTo(200));
        }
    }
}