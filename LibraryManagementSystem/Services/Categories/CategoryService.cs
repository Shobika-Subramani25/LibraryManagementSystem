using AutoMapper;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs.Categories;
using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services.Categories
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public CategoryService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<CategoryResponseDto> AddCategoryAsync(CreateCategoryDto createCategoryDto)
        {
            var exists = await _context.Categories.AnyAsync(c => c.CategoryName == createCategoryDto.CategoryName);

            if (exists)
            {
                throw new AppException("Category already exists.", 400);
            }

            var category = _mapper.Map<Category>(createCategoryDto);

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return _mapper.Map<CategoryResponseDto>(category);
        }

        public async Task<List<CategoryResponseDto>> GetAllCategoriesAsync()
        {
            var categories = await _context.Categories.ToListAsync();

            return _mapper.Map<List<CategoryResponseDto>>(categories);
        }

        public async Task<CategoryResponseDto> GetCategoryByIdAsync(int categoryId)
        {
            var category = await _context.Categories.FindAsync(categoryId);

            if (category == null)
            {
                throw new AppException("Category not found.", 400);
            }

            return _mapper.Map<CategoryResponseDto>(category);
        }

        public async Task<CategoryResponseDto> UpdateCategoryAsync(int categoryId, UpdateCategoryDto updateCategoryDto)
        {
            var category = await _context.Categories.FindAsync(categoryId);

            if (category == null)
            {
                throw new AppException("Category not found.", 400);
            }

            category.CategoryName = updateCategoryDto.CategoryName;

            await _context.SaveChangesAsync();

            return _mapper.Map<CategoryResponseDto>(category);
        }

        public async Task<bool> DeleteCategoryAsync(int categoryId)
        {
            var category = await _context.Categories.FindAsync(categoryId);

            if (category == null)
            {
                throw new AppException("Category not found.", 400);
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}