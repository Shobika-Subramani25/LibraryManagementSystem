using LibraryManagementSystem.Controllers;
using LibraryManagementSystem.DTOs.Borrow;
using LibraryManagementSystem.Services.Borrow;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Security.Claims;

namespace LibraryManagementSystem.Tests.Controllers
{
    [TestFixture]
    public class BorrowControllerTests
    {
        private Mock<IBorrowService> _borrowServiceMock;
        private BorrowController _controller;

        [SetUp]
        public void Setup()
        {
            _borrowServiceMock = new Mock<IBorrowService>();
            _controller = new BorrowController(_borrowServiceMock.Object);

            var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.NameIdentifier, "1"),
                new Claim(ClaimTypes.Role, "Admin")
            }, "mock"));

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = user
                }
            };
        }

        [Test]
        public async Task BorrowBook_ShouldReturnOkResult()
        {
            var dto = new BorrowBookDto
            {
                UserId = 1,
                BookId = 1
            };

            var response = new BorrowResponseDto
            {
                BorrowId = 1,
                UserId = 1,
                BookId = 1,
                BookStatus = "Borrowed"
            };

            _borrowServiceMock
                .Setup(x => x.BorrowBookAsync(dto))
                .ReturnsAsync(response);

            var result = await _controller.BorrowBook(dto);

            var okResult = result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult!.StatusCode, Is.EqualTo(200));
            Assert.That(okResult.Value, Is.EqualTo(response));
        }

        [Test]
        public async Task ReturnBook_ShouldReturnOkResult()
        {
            var response = new BorrowResponseDto
            {
                BorrowId = 1,
                UserId = 1,
                BookId = 1,
                BookStatus = "Returned"
            };

            _borrowServiceMock
                .Setup(x => x.GetBorrowTransactionByIdAsync(1))
                .ReturnsAsync(response);

            _borrowServiceMock
                .Setup(x => x.ReturnBookAsync(1))
                .ReturnsAsync(response);

            var result = await _controller.ReturnBook(1);

            var okResult = result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult!.StatusCode, Is.EqualTo(200));
            Assert.That(okResult.Value, Is.EqualTo(response));
        }

        [Test]
        public async Task MarkBookAsLost_ShouldReturnOkResult()
        {
            var response = new BorrowResponseDto
            {
                BorrowId = 1,
                UserId = 1,
                BookId = 1,
                BookStatus = "Lost",
                FineAmount = 500
            };

            _borrowServiceMock
                .Setup(x => x.GetBorrowTransactionByIdAsync(1))
                .ReturnsAsync(response);

            _borrowServiceMock
                .Setup(x => x.MarkBookAsLostAsync(1))
                .ReturnsAsync(response);

            var result = await _controller.MarkBookAsLost(1);

            var okResult = result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult!.StatusCode, Is.EqualTo(200));
            Assert.That(okResult.Value, Is.EqualTo(response));
        }
    }
}