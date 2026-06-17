using AutoMapper;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs.Publishers;
using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services.Publishers
{
    public class PublisherService : IPublisherService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public PublisherService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PublisherResponseDto> AddPublisherAsync(CreatePublisherDto createPublisherDto)
        {
            var exists = await _context.Publishers.AnyAsync(p => p.PublisherName == createPublisherDto.PublisherName);

            if (exists)
            {
                throw new AppException("Publisher already exists.", 400);
            }

            var publisher = _mapper.Map<Publisher>(createPublisherDto);

            _context.Publishers.Add(publisher);
            await _context.SaveChangesAsync();

            return _mapper.Map<PublisherResponseDto>(publisher);
        }

        public async Task<List<PublisherResponseDto>> GetAllPublishersAsync()
        {
            var publishers = await _context.Publishers.ToListAsync();

            return _mapper.Map<List<PublisherResponseDto>>(publishers);
        }

        public async Task<PublisherResponseDto> GetPublisherByIdAsync(int publisherId)
        {
            var publisher = await _context.Publishers.FindAsync(publisherId);

            if (publisher == null)
            {
                throw new AppException("Publisher not found.", 400);
            }

            return _mapper.Map<PublisherResponseDto>(publisher);
        }

        public async Task<PublisherResponseDto> UpdatePublisherAsync(int publisherId, UpdatePublisherDto updatePublisherDto)
        {
            var publisher = await _context.Publishers.FindAsync(publisherId);

            if (publisher == null)
            {
                throw new AppException("Publisher not found.", 400);
            }

            publisher.PublisherName = updatePublisherDto.PublisherName;

            await _context.SaveChangesAsync();

            return _mapper.Map<PublisherResponseDto>(publisher);
        }

        public async Task<bool> DeletePublisherAsync(int publisherId)
        {
            var publisher = await _context.Publishers.FindAsync(publisherId);

            if (publisher == null)
            {
                throw new AppException("Publisher not found.", 400);
            }

            _context.Publishers.Remove(publisher);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}