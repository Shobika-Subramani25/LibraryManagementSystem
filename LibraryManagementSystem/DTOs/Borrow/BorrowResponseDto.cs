namespace LibraryManagementSystem.DTOs.Borrow
{
    public class BorrowResponseDto
    {
        public int BorrowId { get; set; }

        public int UserId { get; set; }

        public int BookId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string BookTitle { get; set; } = string.Empty;

        public DateTime BorrowDate { get; set; }

        public DateTime DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public decimal FineAmount { get; set; }

        public string BookStatus { get; set; } = string.Empty;
    }
}