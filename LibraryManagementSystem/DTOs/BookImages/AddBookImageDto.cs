namespace LibraryManagementSystem.DTOs.BookImages
{
    public class AddBookImageDto
    {
        public int BookId { get; set; }

        public string ImageUrl { get; set; } = string.Empty;
    }
}