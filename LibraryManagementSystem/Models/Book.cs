using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
   
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Publisher is required.")]
        public int PublisherId { get; set; }

        [Required(ErrorMessage = "Book title is required.")]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "ISBN is required.")]
        [StringLength(30)]
        public string ISBN { get; set; } = string.Empty;

        [Required(ErrorMessage = "Publication date is required.")]
        public DateTime PublicationDate { get; set; }

        [Required(ErrorMessage = "Edition is required.")]
        [StringLength(50)]
        public string Edition { get; set; } = string.Empty;

        [Required(ErrorMessage = "Language is required.")]
        [StringLength(50)]
        public string Language { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required(ErrorMessage = "Number of pages is required.")]
        public int NumberOfPages { get; set; }

        [Required(ErrorMessage = "Cost of book is required.")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal CostOfBook { get; set; }

        [Required(ErrorMessage = "Total copies is required.")]
        public int TotalCopies { get; set; } = 1;

        [Required(ErrorMessage = "Available copies is required.")]
        public int AvailableCopies { get; set; } = 1;
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }
        [ForeignKey("PublisherId")]
        public Publisher? Publisher { get; set; }
        public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
        public ICollection<BookImage> BookImages { get; set; } = new List<BookImage>();
        public ICollection<BorrowTransaction> BorrowTransactions { get; set; } = new List<BorrowTransaction>();
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}