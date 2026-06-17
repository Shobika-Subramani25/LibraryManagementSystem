using AutoMapper;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs.Categories;
using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Mappings;
using LibraryManagementSystem.Services.Categories;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Tests.Services
{
    [TestFixture]
    public class CategoryServiceTests
    {
        private AppDbContext _context = null!;
        private IMapper _mapper = null!;
        private CategoryService _categoryService = null!;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);

            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });

            _mapper = mapperConfig.CreateMapper();

            _categoryService = new CategoryService(_context, _mapper);
        }

        [Test]
        public async Task AddCategoryAsync_ShouldAddCategory()
        {
            var dto = new CreateCategoryDto
            {
                CategoryName = "Programming"
            };

            var result = await _categoryService.AddCategoryAsync(dto);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.CategoryName, Is.EqualTo("Programming"));
        }

        [Test]
        public async Task GetAllCategoriesAsync_ShouldReturnCategories()
        {
            await _categoryService.AddCategoryAsync(new CreateCategoryDto
            {
                CategoryName = "Programming"
            });

            var result = await _categoryService.GetAllCategoriesAsync();

            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public void AddCategoryAsync_DuplicateCategory_ShouldThrowException()
        {
            Assert.ThrowsAsync<AppException>(async () =>
            {
                await _categoryService.AddCategoryAsync(new CreateCategoryDto
                {
                    CategoryName = "Programming"
                });

                await _categoryService.AddCategoryAsync(new CreateCategoryDto
                {
                    CategoryName = "Programming"
                });
            });
        }

        [Test]
        public void GetCategoryByIdAsync_InvalidId_ShouldThrowException()
        {
            Assert.ThrowsAsync<AppException>(async () =>
            {
                await _categoryService.GetCategoryByIdAsync(999);
            });
        }

        [TearDown]
        public void TearDown()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}