using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public class BorrowTransaction
    {
        [Key]
        public int BorrowId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int BookId { get; set; }

        [Required]
        public DateTime BorrowDate { get; set; }

        // Due date = BorrowDate + 10 days
        [Required]
        public DateTime DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        // Rs.5 per day after due date
        [Column(TypeName = "decimal(10,2)")]
        public decimal FineAmount { get; set; } = 0;

        [Required]
        [StringLength(20)]
        public string BookStatus { get; set; } = "Borrowed";

        [ForeignKey(nameof(UserId))]
        public User? User { get; set; }

        [ForeignKey(nameof(BookId))]
        public Book? Book { get; set; }

        public FinePayment? FinePayment { get; set; }
    }
}