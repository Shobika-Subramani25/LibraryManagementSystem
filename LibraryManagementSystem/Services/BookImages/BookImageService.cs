using AutoMapper;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs.BookImages;
using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services.BookImages
{
    public class BookImageService : IBookImageService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public BookImageService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<BookImageResponseDto> AddBookImageAsync(AddBookImageDto addBookImageDto)
        {
            var bookExists = await _context.Books.AnyAsync(b => b.BookId == addBookImageDto.BookId);

            if (!bookExists)
            {
                throw new AppException("Book not found.", 404);
            }

            var bookImage = _mapper.Map<BookImage>(addBookImageDto);

            _context.BookImages.Add(bookImage);
            await _context.SaveChangesAsync();

            return _mapper.Map<BookImageResponseDto>(bookImage);
        }

        public async Task<List<BookImageResponseDto>> GetImagesByBookIdAsync(int bookId)
        {
            var bookExists = await _context.Books.AnyAsync(b => b.BookId == bookId);

            if (!bookExists)
            {
                throw new AppException("Book not found.", 404);
            }

            var images = await _context.BookImages
                .Where(i => i.BookId == bookId)
                .ToListAsync();

            return _mapper.Map<List<BookImageResponseDto>>(images);
        }

        public async Task<bool> DeleteBookImageAsync(int bookImageId)
        {
            var image = await _context.BookImages.FindAsync(bookImageId);

            if (image == null)
            {
                throw new AppException("Book image not found.", 404);
            }

            _context.BookImages.Remove(image);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}