using AutoMapper;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs.Notifications;
using LibraryManagementSystem.DTOs.Payments;
using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Email;
using LibraryManagementSystem.Services.Pdf;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services.Payments
{
    public class PaymentService : IPaymentService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;
        private readonly IPdfService _pdfService;

        public PaymentService(
            AppDbContext context,
            IMapper mapper,
            IEmailService emailService,
            IPdfService pdfService)
        {
            _context = context;
            _mapper = mapper;
            _emailService = emailService;
            _pdfService = pdfService;
        }

        public async Task<List<PaymentResponseDto>> GetAllPaymentsAsync()
        {
            var payments = await _context.Payments.ToListAsync();

            return _mapper.Map<List<PaymentResponseDto>>(payments);
        }

        public async Task<PaymentResponseDto> GetPaymentByIdAsync(int transactionId)
        {
            var payment = await _context.Payments.FindAsync(transactionId);

            if (payment == null)
            {
                throw new AppException("Payment not found.", 404);
            }

            return _mapper.Map<PaymentResponseDto>(payment);
        }

        public async Task<PaymentResponseDto> PayFineAsync(CreatePaymentDto createPaymentDto)
        {
            var finePayment = await _context.FinePayments
                .FirstOrDefaultAsync(f => f.PaymentId == createPaymentDto.PaymentId);

            if (finePayment == null)
            {
                throw new AppException("Fine payment record not found.", 404);
            }

            if (finePayment.FineStatus == "Paid")
            {
                throw new AppException("Fine is already paid.", 400);
            }

            if (createPaymentDto.AmountPaid <= 0)
            {
                throw new AppException("Amount paid must be greater than zero.", 400);
            }

            if (createPaymentDto.AmountPaid < finePayment.FineAmount)
            {
                throw new AppException("Amount paid is less than fine amount.", 400);
            }

            var payment = new Payment
            {
                PaymentId = createPaymentDto.PaymentId,
                AmountPaid = createPaymentDto.AmountPaid,
                PaymentMethod = createPaymentDto.PaymentMethod,
                PaymentDate = DateTime.Now
            };

            finePayment.FineStatus = "Paid";

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            return _mapper.Map<PaymentResponseDto>(payment);
        }

        public async Task<bool> SendFineReminderAsync(FineReminderDto fineReminderDto)
        {
            var finePayment = await _context.FinePayments
                .Include(f => f.User)
                .FirstOrDefaultAsync(f => f.PaymentId == fineReminderDto.FinePaymentId);

            if (finePayment == null)
            {
                throw new AppException("Fine payment record not found.", 404);
            }

            if (finePayment.FineStatus == "Paid")
            {
                throw new AppException("Fine is already paid.", 400);
            }

            var message = string.IsNullOrWhiteSpace(fineReminderDto.Message)
                ? $"You have a pending fine amount of Rs.{finePayment.FineAmount}. Please pay it as soon as possible."
                : fineReminderDto.Message;

            var notification = new Notification
            {
                UserId = finePayment.UserId,
                NotificationType = "Fine Reminder",
                Message = message,
                NotificationDate = DateTime.Now,
                Status = "Unread"
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            if (finePayment.User != null)
            {
                await _emailService.SendEmailAsync(
                    finePayment.User.Email,
                    "Library Fine Payment Reminder",
                    message);
            }

            return true;
        }

        public async Task<List<FinePaymentResponseDto>> GetPendingFinesAsync()
        {
            var fines = await _context.FinePayments
                .Include(f => f.User)
                .Where(f => f.FineStatus == "Pending")
                .Select(f => new FinePaymentResponseDto
                {
                    FinePaymentId = f.PaymentId,
                    BorrowId = f.BorrowId,
                    UserId = f.UserId,
                    UserName = f.User != null ? f.User.Name : string.Empty,
                    FineAmount = f.FineAmount,
                    FineStatus = f.FineStatus
                })
                .ToListAsync();

            return fines;
        }

        public async Task<List<FinePaymentResponseDto>> GetPendingFinesByUserIdAsync(int userId)
        {
            var userExists = await _context.Users.AnyAsync(u => u.UserId == userId);

            if (!userExists)
            {
                throw new AppException("User not found.", 404);
            }

            var fines = await _context.FinePayments
                .Include(f => f.User)
                .Where(f => f.UserId == userId && f.FineStatus == "Pending")
                .Select(f => new FinePaymentResponseDto
                {
                    FinePaymentId = f.PaymentId,
                    BorrowId = f.BorrowId,
                    UserId = f.UserId,
                    UserName = f.User != null ? f.User.Name : string.Empty,
                    FineAmount = f.FineAmount,
                    FineStatus = f.FineStatus
                })
                .ToListAsync();

            return fines;
        }

        public async Task<bool> EmailPaymentReceiptAsync(int transactionId)
        {
            var payment = await _context.Payments
                .Include(p => p.FinePayment)
                    .ThenInclude(f => f.User)
                .FirstOrDefaultAsync(p => p.TransactionId == transactionId);

            if (payment == null)
            {
                throw new AppException("Payment not found.", 404);
            }

            if (payment.FinePayment == null)
            {
                throw new AppException("Fine payment details not found.", 404);
            }

            if (payment.FinePayment.User == null)
            {
                throw new AppException("User details not found.", 404);
            }

            var user = payment.FinePayment.User;

            var pdfBytes = _pdfService.GenerateFineReceiptPdf(
                user.Name,
                payment.TransactionId,
                payment.FinePayment.BorrowId,
                payment.AmountPaid,
                payment.PaymentMethod,
                payment.PaymentDate);

            await _emailService.SendEmailWithAttachmentAsync(
                user.Email,
                "Library Fine Payment Receipt",
                "Please find attached your fine payment receipt.",
                pdfBytes,
                $"FineReceipt_{payment.TransactionId}.pdf");

            return true;
        }

        public async Task<byte[]> DownloadReceiptAsync(int transactionId)
        {
            var payment = await _context.Payments
                .Include(p => p.FinePayment)
                    .ThenInclude(f => f.User)
                .FirstOrDefaultAsync(p => p.TransactionId == transactionId);

            if (payment == null)
            {
                throw new AppException("Payment not found.", 404);
            }

            if (payment.FinePayment == null)
            {
                throw new AppException("Fine payment details not found.", 404);
            }

            if (payment.FinePayment.User == null)
            {
                throw new AppException("User details not found.", 404);
            }

            return _pdfService.GenerateFineReceiptPdf(
                payment.FinePayment.User.Name,
                payment.TransactionId,
                payment.FinePayment.BorrowId,
                payment.AmountPaid,
                payment.PaymentMethod,
                payment.PaymentDate);
        }
    }
}