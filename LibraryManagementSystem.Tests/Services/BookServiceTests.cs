using AutoMapper;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs.Books;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Books;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace LibraryManagementSystem.Tests.Services
{
    [TestFixture]
    public class BookServiceTests
    {
        private AppDbContext _context;
        private Mock<IMapper> _mapperMock;
        private BookService _bookService;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _mapperMock = new Mock<IMapper>();
            _bookService = new BookService(_context, _mapperMock.Object);
        }

        [Test]
        public async Task GetBookByIdAsync_ShouldReturnBook()
        {
            var category = new Category { CategoryId = 1, CategoryName = "Programming" };
            var publisher = new Publisher { PublisherId = 1, PublisherName = "Pearson" };

            var book = new Book
            {
                Title = "Clean Code",
                ISBN = "ISBN001",
                Category = category,
                Publisher = publisher,
                Edition = "1st",
                Language = "English",
                Description = "Programming",
                NumberOfPages = 300,
                CostOfBook = 500,
                TotalCopies = 10,
                AvailableCopies = 10
            };

            _context.Categories.Add(category);
            _context.Publishers.Add(publisher);
            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            _mapperMock
                .Setup(m => m.Map<BookResponseDto>(It.IsAny<Book>()))
                .Returns((Book b) => new BookResponseDto
                {
                    BookId = b.BookId,
                    Title = b.Title
                });

            var result = await _bookService.GetBookByIdAsync(book.BookId);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Title, Is.EqualTo("Clean Code"));
        }

        [Test]
        public async Task DeleteBookAsync_ShouldDeleteBook()
        {
            var category = new Category { CategoryId = 1, CategoryName = "Programming" };
            var publisher = new Publisher { PublisherId = 1, PublisherName = "Pearson" };

            var book = new Book
            {
                Title = "Clean Code",
                ISBN = "ISBN001",
                Category = category,
                Publisher = publisher,
                Edition = "1st",
                Language = "English",
                Description = "Programming",
                NumberOfPages = 300,
                CostOfBook = 500,
                TotalCopies = 10,
                AvailableCopies = 10
            };

            _context.Categories.Add(category);
            _context.Publishers.Add(publisher);
            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            var result = await _bookService.DeleteBookAsync(book.BookId);

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task GetBookTitleSuggestionsAsync_ShouldReturnSuggestions()
        {
            var category = new Category { CategoryId = 1, CategoryName = "Programming" };
            var publisher = new Publisher { PublisherId = 1, PublisherName = "Pearson" };

            _context.Categories.Add(category);
            _context.Publishers.Add(publisher);

            _context.Books.Add(new Book
            {
                Title = "Clean Code",
                ISBN = "ISBN001",
                Category = category,
                Publisher = publisher,
                Edition = "1st",
                Language = "English",
                Description = "Programming",
                NumberOfPages = 300,
                CostOfBook = 500,
                TotalCopies = 10,
                AvailableCopies = 10
            });

            await _context.SaveChangesAsync();

            var result = await _bookService.GetBookTitleSuggestionsAsync("Clean");

            Assert.That(result.Count, Is.EqualTo(1));
        }

        [TearDown]
        public void TearDown()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}