using LibraryManagementSystem.Pagination;
using LibraryManagementSystem.DTOs.Books;

namespace LibraryManagementSystem.Services.Books
{
    public interface IBookService
    {
        Task<BookResponseDto> AddBookAsync(CreateBookDto createBookDto);
        Task<PagedResponseDto<BookResponseDto>> GetAllBooksAsync(
    int pageNumber,
    int pageSize,
    string? title,
    string? categoryName,
    string? sortBy,
    bool descending);

        Task<BookResponseDto> GetBookByIdAsync(int bookId);

        Task<BookResponseDto> UpdateBookAsync(int bookId, UpdateBookDto updateBookDto);

        Task<bool> DeleteBookAsync(int bookId);

        Task<List<string>> GetBookTitleSuggestionsAsync(string searchText);

    }
}