using LibraryManagementSystem.Controllers;
using LibraryManagementSystem.DTOs.Books;
using LibraryManagementSystem.Pagination;
using LibraryManagementSystem.Services.Books;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace LibraryManagementSystem.Tests.Controllers
{
    [TestFixture]
    public class BookControllerTests
    {
        private Mock<IBookService> _bookServiceMock;
        private BooksController _controller;

        [SetUp]
        public void Setup()
        {
            _bookServiceMock = new Mock<IBookService>();
            _controller = new BooksController(_bookServiceMock.Object);
        }

        [Test]
        public async Task AddBook_ShouldReturnOkResult()
        {
            var createDto = new CreateBookDto
            {
                Title = "Clean Code"
            };

            var responseDto = new BookResponseDto
            {
                BookId = 1,
                Title = "Clean Code"
            };

            _bookServiceMock
                .Setup(service => service.AddBookAsync(createDto))
                .ReturnsAsync(responseDto);

            var result = await _controller.AddBook(createDto);

            var okResult = result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.StatusCode, Is.EqualTo(200));
            Assert.That(okResult.Value, Is.EqualTo(responseDto));
        }

        [Test]
        public async Task GetAllBooks_ShouldReturnOkResult()
        {
            var pagedResponse = new PagedResponseDto<BookResponseDto>
            {
                Data = new List<BookResponseDto>
                {
                    new BookResponseDto
                    {
                        BookId = 1,
                        Title = "Clean Code"
                    }
                },
                PageNumber = 1,
                PageSize = 10,
                TotalRecords = 1,
                TotalPages = 1
            };

            _bookServiceMock
                .Setup(service => service.GetAllBooksAsync(
                    1,
                    10,
                    null,
                    null,
                    null,
                    false))
                .ReturnsAsync(pagedResponse);

            var result = await _controller.GetAllBooks();

            var okResult = result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.StatusCode, Is.EqualTo(200));
            Assert.That(okResult.Value, Is.EqualTo(pagedResponse));
        }
    }
}