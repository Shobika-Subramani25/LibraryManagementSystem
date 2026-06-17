using AutoMapper;
using LibraryManagementSystem.DTOs.Books;
using LibraryManagementSystem.DTOs.Categories;
using LibraryManagementSystem.DTOs.Payments;
using LibraryManagementSystem.Mappings;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Tests.Mappings
{
    [TestFixture]
    public class MappingProfileTests
    {
        private IMapper _mapper;

        [SetUp]
        public void Setup()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });

            _mapper = config.CreateMapper();
        }

        [Test]
        public void Category_CreateCategoryDto_To_Category_Mapping_ShouldWork()
        {
            var dto = new CreateCategoryDto
            {
                CategoryName = "Programming"
            };

            var category = _mapper.Map<Category>(dto);

            Assert.That(category.CategoryName, Is.EqualTo("Programming"));
        }

        [Test]
        public void Category_To_CategoryResponseDto_Mapping_ShouldWork()
        {
            var category = new Category
            {
                CategoryId = 1,
                CategoryName = "Programming"
            };

            var response = _mapper.Map<CategoryResponseDto>(category);

            Assert.That(response.CategoryId, Is.EqualTo(1));
            Assert.That(response.CategoryName, Is.EqualTo("Programming"));
        }

        [Test]
        public void Book_To_BookResponseDto_Mapping_ShouldWork()
        {
            var book = new Book
            {
                BookId = 1,
                Title = "Clean Code"
            };

            var response = _mapper.Map<BookResponseDto>(book);

            Assert.That(response.BookId, Is.EqualTo(1));
            Assert.That(response.Title, Is.EqualTo("Clean Code"));
        }

        [Test]
        public void Payment_To_PaymentResponseDto_Mapping_ShouldWork()
        {
            var payment = new Payment
            {
                TransactionId = 1
            };

            var response = _mapper.Map<PaymentResponseDto>(payment);

            Assert.That(response.TransactionId, Is.EqualTo(1));
        }
    }
}