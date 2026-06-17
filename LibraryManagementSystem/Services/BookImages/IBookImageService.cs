using LibraryManagementSystem.DTOs.BookImages;

namespace LibraryManagementSystem.Services.BookImages
{
    public interface IBookImageService
    {
        Task<BookImageResponseDto> AddBookImageAsync(AddBookImageDto addBookImageDto);

        Task<List<BookImageResponseDto>> GetImagesByBookIdAsync(int bookId);

        Task<bool> DeleteBookImageAsync(int bookImageId);
    }
}