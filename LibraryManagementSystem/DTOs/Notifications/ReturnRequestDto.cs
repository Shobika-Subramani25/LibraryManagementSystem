namespace LibraryManagementSystem.DTOs.Notifications
{
    public class ReturnRequestDto
    {
        public int BorrowId { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}