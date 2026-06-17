using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.DTOs.Categories
{
    public class UpdateCategoryDto
    {
        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; } = string.Empty;
    }
}