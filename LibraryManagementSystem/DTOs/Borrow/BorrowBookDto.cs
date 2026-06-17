using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.DTOs.Borrow
{
    public class BorrowBookDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public int BookId { get; set; }
    }
}