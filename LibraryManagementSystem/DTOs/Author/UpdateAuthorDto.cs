using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.DTOs.Authors
{
    public class UpdateAuthorDto
    {
        [Required]
        [StringLength(100)]
        public string AuthorName { get; set; } = string.Empty;
    }
}