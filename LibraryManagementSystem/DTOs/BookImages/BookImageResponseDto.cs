namespace LibraryManagementSystem.DTOs.BookImages
{
    public class BookImageResponseDto
    {
        public int BookImageId { get; set; }

        public int BookId { get; set; }

        public string ImageUrl { get; set; } = string.Empty;
    }
}