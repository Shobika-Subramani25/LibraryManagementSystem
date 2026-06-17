using AutoMapper;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs.Borrow;
using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Borrow;
using LibraryManagementSystem.Services.Email;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace LibraryManagementSystem.Tests.Services
{
    [TestFixture]
    public class BorrowServiceTests
    {
        private AppDbContext _context;
        private Mock<IMapper> _mapperMock;
        private Mock<IEmailService> _emailServiceMock;
        private BorrowService _borrowService;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);

            _mapperMock = new Mock<IMapper>();
            _emailServiceMock = new Mock<IEmailService>();

            _mapperMock
                .Setup(m => m.Map<BorrowResponseDto>(It.IsAny<BorrowTransaction>()))
                .Returns((BorrowTransaction b) => new BorrowResponseDto
                {
                    BorrowId = b.BorrowId,
                    UserId = b.UserId,
                    BookId = b.BookId,
                    BookStatus = b.BookStatus,
                    FineAmount = b.FineAmount
                });

            _borrowService = new BorrowService(
                _context,
                _mapperMock.Object,
                _emailServiceMock.Object);
        }

        [Test]
        public async Task BorrowBookAsync_ShouldBorrowBook_WhenBookAvailable()
        {
            var user = new User
            {
                UserId = 1,
                RoleId = 2,
                Name = "Shobi",
                Gender = "Female",
                ContactNumber = "9876543210",
                Address = "Salem",
                Email = "shobi@gmail.com",
                PasswordHash = "hash"
            };

            var book = new Book
            {
                BookId = 1,
                CategoryId = 1,
                PublisherId = 1,
                Title = "Clean Code",
                ISBN = "ISBN001",
                PublicationDate = DateTime.Now,
                Edition = "1st",
                Language = "English",
                Description = "Programming book",
                NumberOfPages = 300,
                CostOfBook = 500,
                TotalCopies = 5,
                AvailableCopies = 2
            };

            _context.Users.Add(user);
            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            var dto = new BorrowBookDto
            {
                UserId = 1,
                BookId = 1
            };

            var result = await _borrowService.BorrowBookAsync(dto);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.BookStatus, Is.EqualTo("Borrowed"));
            Assert.That(book.AvailableCopies, Is.EqualTo(1));
        }

        [Test]
        public void BorrowBookAsync_ShouldThrowException_WhenBookNotAvailable()
        {
            var user = new User
            {
                UserId = 1,
                RoleId = 2,
                Name = "Shobi",
                Gender = "Female",
                ContactNumber = "9876543210",
                Address = "Salem",
                Email = "shobi@gmail.com",
                PasswordHash = "hash"
            };

            var book = new Book
            {
                BookId = 1,
                CategoryId = 1,
                PublisherId = 1,
                Title = "Clean Code",
                ISBN = "ISBN001",
                PublicationDate = DateTime.Now,
                Edition = "1st",
                Language = "English",
                Description = "Programming book",
                NumberOfPages = 300,
                CostOfBook = 500,
                TotalCopies = 5,
                AvailableCopies = 0
            };

            _context.Users.Add(user);
            _context.Books.Add(book);
            _context.SaveChanges();

            var dto = new BorrowBookDto
            {
                UserId = 1,
                BookId = 1
            };

            Assert.ThrowsAsync<AppException>(async () =>
                await _borrowService.BorrowBookAsync(dto));
        }

        [Test]
        public async Task MarkBookAsLostAsync_ShouldMarkBookAsLost()
        {
            var user = new User
            {
                RoleId = 2,
                Name = "Shobi",
                Gender = "Female",
                ContactNumber = "9876543210",
                Address = "Salem",
                Email = "shobi@gmail.com",
                PasswordHash = "hash"
            };

            var book = new Book
            {
                CategoryId = 1,
                PublisherId = 1,
                Title = "Clean Code",
                ISBN = "ISBN001",
                PublicationDate = DateTime.Now,
                Edition = "1st",
                Language = "English",
                Description = "Programming book",
                NumberOfPages = 300,
                CostOfBook = 500,
                TotalCopies = 5,
                AvailableCopies = 1
            };

            _context.Users.Add(user);
            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            var borrow = new BorrowTransaction
            {
                UserId = user.UserId,
                BookId = book.BookId,
                BorrowDate = DateTime.Now.AddDays(-5),
                DueDate = DateTime.Now.AddDays(5),
                BookStatus = "Borrowed",
                FineAmount = 0
            };

            _context.BorrowTransactions.Add(borrow);
            await _context.SaveChangesAsync();

            var result = await _borrowService.MarkBookAsLostAsync(borrow.BorrowId);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.BookStatus, Is.EqualTo("Lost"));
            Assert.That(result.FineAmount, Is.EqualTo(500));
        }


        [TearDown]
        public void TearDown()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}