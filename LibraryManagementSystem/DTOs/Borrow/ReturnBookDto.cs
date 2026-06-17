using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.DTOs.Borrow
{
    public class ReturnBookDto
    {
        [Required]
        public int BorrowId { get; set; }

        public bool IsLost { get; set; } = false;
    }
}