using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public class BookImage
    {
        [Key]
        public int ImageId { get; set; }

        [Required(ErrorMessage = "Book is required.")]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Image URL is required.")]
        public string ImageUrl { get; set; } = string.Empty;
        [ForeignKey("BookId")]
        public Book? Book { get; set; }
    }
}