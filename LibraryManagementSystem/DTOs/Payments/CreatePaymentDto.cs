using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.DTOs.Payments
{
    public class CreatePaymentDto
    {
        [Required]
        public int PaymentId { get; set; }

        [Required]
        public decimal AmountPaid { get; set; }

        [Required]
        public string PaymentMethod { get; set; } = string.Empty;
    }
}