using LibraryManagementSystem.DTOs.Categories;

namespace LibraryManagementSystem.Services.Categories
{
    public interface ICategoryService
    {
        Task<CategoryResponseDto> AddCategoryAsync(CreateCategoryDto createCategoryDto);

        Task<List<CategoryResponseDto>> GetAllCategoriesAsync();

        Task<CategoryResponseDto> GetCategoryByIdAsync(int categoryId);

        Task<CategoryResponseDto> UpdateCategoryAsync(int categoryId, UpdateCategoryDto updateCategoryDto);

        Task<bool> DeleteCategoryAsync(int categoryId);
    }
}