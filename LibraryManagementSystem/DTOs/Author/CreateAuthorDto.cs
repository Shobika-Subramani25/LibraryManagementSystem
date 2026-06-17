using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.DTOs.Authors
{
    public class CreateAuthorDto
    {
        [Required]
        [StringLength(100)]
        public string AuthorName { get; set; } = string.Empty;
    }
}