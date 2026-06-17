namespace LibraryManagementSystem.DTOs.Payments
{
    public class FinePaymentResponseDto
    {
        public int FinePaymentId { get; set; }
        public int BorrowId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public decimal FineAmount { get; set; }
        public string FineStatus { get; set; } = string.Empty;
    }
}