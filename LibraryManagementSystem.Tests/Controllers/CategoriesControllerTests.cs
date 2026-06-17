using LibraryManagementSystem.Controllers;
using LibraryManagementSystem.DTOs.Categories;
using LibraryManagementSystem.Services.Categories;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace LibraryManagementSystem.Tests.Controllers
{
    [TestFixture]
    public class CategoriesControllerTests
    {
        private Mock<ICategoryService> _categoryServiceMock;
        private CategoriesController _controller;

        [SetUp]
        public void Setup()
        {
            _categoryServiceMock = new Mock<ICategoryService>();
            _controller = new CategoriesController(_categoryServiceMock.Object);
        }

        [Test]
        public async Task GetAllCategories_ShouldReturnOkResult()
        {
            var categories = new List<CategoryResponseDto>
            {
                new CategoryResponseDto
                {
                    CategoryId = 1,
                    CategoryName = "Programming"
                }
            };

            _categoryServiceMock
                .Setup(service => service.GetAllCategoriesAsync())
                .ReturnsAsync(categories);

            var result = await _controller.GetAllCategories();

            var okResult = result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.StatusCode, Is.EqualTo(200));
            Assert.That(okResult.Value, Is.EqualTo(categories));
        }

        [Test]
        public async Task AddCategory_ShouldReturnOkResult()
        {
            var createDto = new CreateCategoryDto
            {
                CategoryName = "Programming"
            };

            var responseDto = new CategoryResponseDto
            {
                CategoryId = 1,
                CategoryName = "Programming"
            };

            _categoryServiceMock
                .Setup(service => service.AddCategoryAsync(createDto))
                .ReturnsAsync(responseDto);

            var result = await _controller.AddCategory(createDto);

            var okResult = result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.StatusCode, Is.EqualTo(200));
            Assert.That(okResult.Value, Is.EqualTo(responseDto));
        }
    }
}