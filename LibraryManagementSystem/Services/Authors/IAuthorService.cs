using LibraryManagementSystem.DTOs.Authors;

namespace LibraryManagementSystem.Services.Authors
{
    public interface IAuthorService
    {
        Task<AuthorResponseDto> AddAuthorAsync(CreateAuthorDto createAuthorDto);

        Task<List<AuthorResponseDto>> GetAllAuthorsAsync();

        Task<AuthorResponseDto> GetAuthorByIdAsync(int authorId);

        Task<AuthorResponseDto> UpdateAuthorAsync(int authorId, UpdateAuthorDto updateAuthorDto);

        Task<bool> DeleteAuthorAsync(int authorId);
    }
}