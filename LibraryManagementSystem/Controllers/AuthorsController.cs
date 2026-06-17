using Asp.Versioning;
using LibraryManagementSystem.DTOs.Authors;
using LibraryManagementSystem.Services.Authors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorService _authorService;

        public AuthorsController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddAuthor(CreateAuthorDto createAuthorDto)
        {
            return Ok(await _authorService.AddAuthorAsync(createAuthorDto));
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllAuthors()
        {
            return Ok(await _authorService.GetAllAuthorsAsync());
        }

        [HttpGet("{authorId}")]
        [Authorize]
        public async Task<IActionResult> GetAuthorById(int authorId)
        {
            return Ok(await _authorService.GetAuthorByIdAsync(authorId));
        }

        [HttpPut("{authorId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateAuthor(int authorId, UpdateAuthorDto updateAuthorDto)
        {
            return Ok(await _authorService.UpdateAuthorAsync(authorId, updateAuthorDto));
        }

        [HttpDelete("{authorId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteAuthor(int authorId)
        {
            return Ok(await _authorService.DeleteAuthorAsync(authorId));
        }
    }
}