using Asp.Versioning;
using LibraryManagementSystem.DTOs.Notifications;
using LibraryManagementSystem.DTOs.Payments;
using LibraryManagementSystem.Services.Payments;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("pay-fine")]
        public async Task<IActionResult> PayFine(CreatePaymentDto createPaymentDto)
        {
            return Ok(await _paymentService.PayFineAsync(createPaymentDto));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllPayments()
        {
            return Ok(await _paymentService.GetAllPaymentsAsync());
        }

        [HttpGet("{transactionId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPaymentById(int transactionId)
        {
            return Ok(await _paymentService.GetPaymentByIdAsync(transactionId));
        }

        [HttpGet("pending-fines")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPendingFines()
        {
            return Ok(await _paymentService.GetPendingFinesAsync());
        }

        [HttpPost("fine-reminder")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SendFineReminder(FineReminderDto fineReminderDto)
        {
            var result = await _paymentService.SendFineReminderAsync(fineReminderDto);

            return Ok(new
            {
                message = "Fine reminder sent successfully",
                success = result
            });
        }
        [HttpGet("user/{userId}/pending-fines")]
        public async Task<IActionResult> GetPendingFinesByUserId(int userId)
        {
            var loggedInUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var role = User.FindFirst(ClaimTypes.Role)!.Value;

            if (role != "Admin" && loggedInUserId != userId)
            {
                return Forbid();
            }

            return Ok(await _paymentService.GetPendingFinesByUserIdAsync(userId));
        }

        [HttpPost("email-receipt/{transactionId}")]
        [Authorize]
        public async Task<IActionResult> EmailPaymentReceipt(int transactionId)
        {
            var result = await _paymentService.EmailPaymentReceiptAsync(transactionId);

            return Ok(new
            {
                message = "Payment receipt emailed successfully",
                success = result
            });
        }

        [HttpGet("receipt/{transactionId}")]
        [Authorize]
        public async Task<IActionResult> DownloadReceipt(int transactionId)
        {
            var pdfBytes = await _paymentService.DownloadReceiptAsync(transactionId);

            return File(
                pdfBytes,
                "application/pdf",
                $"FineReceipt_{transactionId}.pdf");
        }

    }
}