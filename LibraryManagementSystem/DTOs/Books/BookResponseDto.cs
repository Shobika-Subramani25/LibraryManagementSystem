namespace LibraryManagementSystem.DTOs.Books
{
    public class BookResponseDto
    {
        public int BookId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string ISBN { get; set; } = string.Empty;

        public List<string> AuthorNames { get; set; } = new List<string>();

        public string PublisherName { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public string Language { get; set; } = string.Empty;

        public string Edition { get; set; } = string.Empty;

        public DateTime PublicationDate { get; set; }
        public string? Description { get; set; }

        public decimal CostOfBook { get; set; }
        public int AvailableCopies { get; set; }

    }
}