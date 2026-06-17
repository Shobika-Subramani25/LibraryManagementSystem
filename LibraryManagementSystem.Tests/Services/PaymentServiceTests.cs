using AutoMapper;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs.Payments;
using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Email;
using LibraryManagementSystem.Services.Payments;
using LibraryManagementSystem.Services.Pdf;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace LibraryManagementSystem.Tests.Services
{
    [TestFixture]
    public class PaymentServiceTests
    {
        private AppDbContext _context;
        private Mock<IMapper> _mapperMock;
        private Mock<IEmailService> _emailServiceMock;
        private Mock<IPdfService> _pdfServiceMock;
        private PaymentService _paymentService;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);

            _mapperMock = new Mock<IMapper>();
            _emailServiceMock = new Mock<IEmailService>();
            _pdfServiceMock = new Mock<IPdfService>();

            _paymentService = new PaymentService(
                _context,
                _mapperMock.Object,
                _emailServiceMock.Object,
                _pdfServiceMock.Object);
        }

        [Test]
        public async Task PayFineAsync_ShouldPayFineSuccessfully()
        {
            var finePayment = new FinePayment
            {
                PaymentId = 1,
                BorrowId = 1,
                UserId = 1,
                FineAmount = 100,
                FineStatus = "Pending"
            };

            _context.FinePayments.Add(finePayment);
            await _context.SaveChangesAsync();

            var dto = new CreatePaymentDto
            {
                PaymentId = 1,
                AmountPaid = 100,
                PaymentMethod = "UPI"
            };

            _mapperMock
                .Setup(m => m.Map<PaymentResponseDto>(It.IsAny<Payment>()))
                .Returns((Payment p) => new PaymentResponseDto
                {
                    TransactionId = p.TransactionId,
                    PaymentId = p.PaymentId,
                    AmountPaid = p.AmountPaid,
                    PaymentMethod = p.PaymentMethod,
                    PaymentDate = p.PaymentDate
                });

            var result = await _paymentService.PayFineAsync(dto);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.PaymentId, Is.EqualTo(1));

            var updatedFine = await _context.FinePayments.FindAsync(1);
            Assert.That(updatedFine!.FineStatus, Is.EqualTo("Paid"));
        }

        [Test]
        public void PayFineAsync_ShouldThrowException_WhenFineAlreadyPaid()
        {
            var finePayment = new FinePayment
            {
                PaymentId = 1,
                BorrowId = 1,
                UserId = 1,
                FineAmount = 100,
                FineStatus = "Paid"
            };

            _context.FinePayments.Add(finePayment);
            _context.SaveChanges();

            var dto = new CreatePaymentDto
            {
                PaymentId = 1,
                AmountPaid = 100,
                PaymentMethod = "UPI"
            };

            Assert.ThrowsAsync<AppException>(async () =>
                await _paymentService.PayFineAsync(dto));
        }

        [Test]
        public async Task GetPendingFinesAsync_ShouldReturnPendingFines()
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

            var finePayment = new FinePayment
            {
                PaymentId = 1,
                BorrowId = 1,
                UserId = 1,
                User = user,
                FineAmount = 100,
                FineStatus = "Pending"
            };

            _context.Users.Add(user);
            _context.FinePayments.Add(finePayment);
            await _context.SaveChangesAsync();

            var result = await _paymentService.GetPendingFinesAsync();

            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].FineAmount, Is.EqualTo(100));
        }

        [TearDown]
        public void TearDown()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}