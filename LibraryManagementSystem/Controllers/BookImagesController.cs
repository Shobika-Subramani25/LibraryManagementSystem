using Asp.Versioning;
using LibraryManagementSystem.DTOs.BookImages;
using LibraryManagementSystem.Services.BookImages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    [Authorize]
    public class BookImagesController : ControllerBase
    {
        private readonly IBookImageService _bookImageService;

        public BookImagesController(IBookImageService bookImageService)
        {
            _bookImageService = bookImageService;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddBookImage(AddBookImageDto addBookImageDto)
        {
            return Ok(await _bookImageService.AddBookImageAsync(addBookImageDto));
        }

        [HttpGet("book/{bookId}")]
        public async Task<IActionResult> GetImagesByBookId(int bookId)
        {
            return Ok(await _bookImageService.GetImagesByBookIdAsync(bookId));
        }

        [HttpDelete("{bookImageId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteBookImage(int bookImageId)
        {
            return Ok(await _bookImageService.DeleteBookImageAsync(bookImageId));
        }
    }
}