using AutoMapper;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Pagination;
using LibraryManagementSystem.DTOs.Books;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Exceptions;

namespace LibraryManagementSystem.Services.Books
{
    public class BookService : IBookService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public BookService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<BookResponseDto> AddBookAsync(CreateBookDto createBookDto)
        {
            var book = _mapper.Map<Book>(createBookDto);

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            foreach (var authorId in createBookDto.AuthorIds)
            {
                _context.BookAuthors.Add(new BookAuthor
                {
                    BookId = book.BookId,
                    AuthorId = authorId
                });
            }

            await _context.SaveChangesAsync();

            return await GetBookByIdAsync(book.BookId);
        }

        public async Task<PagedResponseDto<BookResponseDto>> GetAllBooksAsync(
            int pageNumber,
            int pageSize,
            string? title,
            string? categoryName,
            string? sortBy,
            bool descending)
        {
            if (pageNumber <= 0)
            {
                pageNumber = 1;
            }

            if (pageSize <= 0)
            {
                pageSize = 10;
            }

            if (pageSize > 100)
            {
                pageSize = 100;
            }

            var query = _context.Books
                .Include(b => b.Category)
                .Include(b => b.Publisher)
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(title))
            {
                query = query.Where(b => b.Title.Contains(title));
            }

            if (!string.IsNullOrWhiteSpace(categoryName))
            {
                query = query.Where(b =>
                    b.Category != null &&
                    b.Category.CategoryName.Contains(categoryName));
            }

            query = sortBy?.ToLower() switch
            {
                "title" => descending ? query.OrderByDescending(b => b.Title) : query.OrderBy(b => b.Title),
                "cost" => descending ? query.OrderByDescending(b => b.CostOfBook) : query.OrderBy(b => b.CostOfBook),
                "publicationdate" => descending ? query.OrderByDescending(b => b.PublicationDate) : query.OrderBy(b => b.PublicationDate),
                _ => query.OrderBy(b => b.BookId)
            };

            var totalRecords = await query.CountAsync();

            var books = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var bookDtos = _mapper.Map<List<BookResponseDto>>(books);

            return new PagedResponseDto<BookResponseDto>
            {
                Data = bookDtos,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
            };
        }

        public async Task<BookResponseDto> GetBookByIdAsync(int bookId)
        {
            var book = await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Publisher)
                .Include(b => b.BookAuthors)
                    .ThenInclude(ba => ba.Author)
                .FirstOrDefaultAsync(b => b.BookId == bookId);

            if (book == null)
            {
                throw new AppException("Book not found.", 404);
            }

            return _mapper.Map<BookResponseDto>(book);
        }

        public async Task<BookResponseDto> UpdateBookAsync(int bookId, UpdateBookDto updateBookDto)
        {
            var book = await _context.Books
                .Include(b => b.BookAuthors)
                .FirstOrDefaultAsync(b => b.BookId == bookId);

            if (book == null)
            {
                throw new AppException("Book not found.", 404);
            }

            _mapper.Map(updateBookDto, book);

            var existingAuthors = _context.BookAuthors.Where(ba => ba.BookId == bookId);
            _context.BookAuthors.RemoveRange(existingAuthors);

            foreach (var authorId in updateBookDto.AuthorIds)
            {
                _context.BookAuthors.Add(new BookAuthor
                {
                    BookId = bookId,
                    AuthorId = authorId
                });
            }

            await _context.SaveChangesAsync();

            return await GetBookByIdAsync(bookId);
        }

        public async Task<bool> DeleteBookAsync(int bookId)
        {
            var book = await _context.Books.FindAsync(bookId);

            if (book == null)
            {
                throw new AppException("Book not found.", 404);
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<string>> GetBookTitleSuggestionsAsync(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return new List<string>();
            }

            return await _context.Books
                .Where(b => b.Title.Contains(searchText))
                .OrderBy(b => b.Title)
                .Select(b => b.Title)
                .Take(5)
                .ToListAsync();
        }
    }
}