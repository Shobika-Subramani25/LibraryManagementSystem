namespace LibraryManagementSystem.DTOs.Payments
{
    public class PaymentResponseDto
    {
        public int TransactionId { get; set; }

        public int PaymentId { get; set; }

        public decimal AmountPaid { get; set; }

        public string PaymentMethod { get; set; } = string.Empty;

        public DateTime PaymentDate { get; set; }
    }
}