using LibraryManagementSystem.DTOs.Notifications;
using LibraryManagementSystem.DTOs.Payments;

namespace LibraryManagementSystem.Services.Payments
{
    public interface IPaymentService
    {
        Task<List<PaymentResponseDto>> GetAllPaymentsAsync();

        Task<PaymentResponseDto> GetPaymentByIdAsync(int transactionId);

        Task<List<FinePaymentResponseDto>> GetPendingFinesAsync();

        Task<PaymentResponseDto> PayFineAsync(CreatePaymentDto createPaymentDto);

        Task<bool> SendFineReminderAsync(FineReminderDto fineReminderDto);

        Task<byte[]> DownloadReceiptAsync(int transactionId);

        Task<bool> EmailPaymentReceiptAsync(int transactionId);

        Task<List<FinePaymentResponseDto>> GetPendingFinesByUserIdAsync(int userId);

    }
}