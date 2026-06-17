using AutoMapper;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs.Authors;
using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services.Authors
{
    public class AuthorService : IAuthorService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public AuthorService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<AuthorResponseDto> AddAuthorAsync(CreateAuthorDto createAuthorDto)
        {
            var author = _mapper.Map<Author>(createAuthorDto);

            _context.Authors.Add(author);

            await _context.SaveChangesAsync();

            return _mapper.Map<AuthorResponseDto>(author);
        }

        public async Task<List<AuthorResponseDto>> GetAllAuthorsAsync()
        {
            var authors = await _context.Authors.ToListAsync();

            return _mapper.Map<List<AuthorResponseDto>>(authors);
        }

        public async Task<AuthorResponseDto> GetAuthorByIdAsync(int authorId)
        {
            var author = await _context.Authors.FindAsync(authorId);

            if (author == null)
            {
                throw new AppException("Author not found.", 400);
            }

            return _mapper.Map<AuthorResponseDto>(author);
        }

        public async Task<AuthorResponseDto> UpdateAuthorAsync(int authorId, UpdateAuthorDto updateAuthorDto)
        {
            var author = await _context.Authors.FindAsync(authorId);

            if (author == null)
            {
                throw new AppException("Author not found.", 400);
            }

            author.AuthorName = updateAuthorDto.AuthorName;

            await _context.SaveChangesAsync();

            return _mapper.Map<AuthorResponseDto>(author);
        }

        public async Task<bool> DeleteAuthorAsync(int authorId)
        {
            var author = await _context.Authors.FindAsync(authorId);

            if (author == null)
            {
                throw new AppException("Author not found.",400);
            }

            _context.Authors.Remove(author);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}