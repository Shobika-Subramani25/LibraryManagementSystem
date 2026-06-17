using LibraryManagementSystem.Controllers;
using LibraryManagementSystem.DTOs.Payments;
using LibraryManagementSystem.Services.Payments;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace LibraryManagementSystem.Tests.Controllers
{
    [TestFixture]
    public class PaymentControllerTests
    {
        private Mock<IPaymentService> _paymentServiceMock;
        private PaymentsController _controller;

        [SetUp]
        public void Setup()
        {
            _paymentServiceMock = new Mock<IPaymentService>();
            _controller = new PaymentsController(_paymentServiceMock.Object);
        }

        [Test]
        public async Task PayFine_ShouldReturnOkResult()
        {
            var dto = new CreatePaymentDto
            {
                PaymentId = 1,
                AmountPaid = 100,
                PaymentMethod = "UPI"
            };

            var response = new PaymentResponseDto
            {
                TransactionId = 1
            };

            _paymentServiceMock
                .Setup(x => x.PayFineAsync(dto))
                .ReturnsAsync(response);

            var result = await _controller.PayFine(dto);

            var okResult = result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.StatusCode, Is.EqualTo(200));
        }
    }
}