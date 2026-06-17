using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public class FinePayment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int BorrowId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal FineAmount { get; set; } = 0;

        [Required]
        [StringLength(20)]
        public string FineStatus { get; set; } = "Pending";

        [ForeignKey(nameof(BorrowId))]
        public BorrowTransaction? BorrowTransaction { get; set; }

        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }

        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}