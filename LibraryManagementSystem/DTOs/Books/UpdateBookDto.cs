using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.DTOs.Books
{
    public class UpdateBookDto
    {
        [Required]
        public int CategoryId { get; set; }

        [Required]
        public int PublisherId { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string ISBN { get; set; } = string.Empty;

        [Required]
        public DateTime PublicationDate { get; set; }

        [Required]
        public string Edition { get; set; } = string.Empty;

        [Required]
        public string Language { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public int NumberOfPages { get; set; }

        [Required]
        public decimal CostOfBook { get; set; }

        [Required]
        public int TotalCopies { get; set; }

        [Required]
        public int AvailableCopies { get; set; }
        [Required]
        public List<int> AuthorIds { get; set; } = new List<int>();

    }
}