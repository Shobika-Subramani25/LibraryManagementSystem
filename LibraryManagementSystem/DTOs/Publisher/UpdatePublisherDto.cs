using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.DTOs.Publishers
{
    public class UpdatePublisherDto
    {
        [Required]
        [StringLength(100)]
        public string PublisherName { get; set; } = string.Empty;
    }
}