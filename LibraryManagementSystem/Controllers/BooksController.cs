using Asp.Versioning;
using LibraryManagementSystem.DTOs.Books;
using LibraryManagementSystem.Services.Books;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddBook(CreateBookDto createBookDto)
        {
            var result = await _bookService.AddBookAsync(createBookDto);
            return Ok(result);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllBooks(
            int pageNumber = 1,
            int pageSize = 10,
            string? title = null,
            string? categoryName = null,
            string? sortBy = null,
            bool descending = false)
        {
            var result = await _bookService.GetAllBooksAsync(
                pageNumber,
                pageSize,
                title,
                categoryName,
                sortBy,
                descending);

            return Ok(result);
        }

        [HttpGet("{bookId}")]
        [Authorize]
        public async Task<IActionResult> GetBookById(int bookId)
        {
            var result = await _bookService.GetBookByIdAsync(bookId);
            return Ok(result);
        }

        [HttpPut("{bookId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateBook(int bookId, UpdateBookDto updateBookDto)
        {
            var result = await _bookService.UpdateBookAsync(bookId, updateBookDto);
            return Ok(result);
        }

        [HttpDelete("{bookId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteBook(int bookId)
        {
            var result = await _bookService.DeleteBookAsync(bookId);
            return Ok(result);
        }

        [HttpGet("suggestions")]
        [Authorize]
        public async Task<IActionResult> GetBookTitleSuggestions(string searchText)
        {
            return Ok(await _bookService.GetBookTitleSuggestionsAsync(searchText));
        }
    }
}