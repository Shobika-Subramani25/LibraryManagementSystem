using LibraryManagementSystem.DTOs.Publishers;

namespace LibraryManagementSystem.Services.Publishers
{
    public interface IPublisherService
    {
        Task<PublisherResponseDto> AddPublisherAsync(CreatePublisherDto createPublisherDto);
        Task<List<PublisherResponseDto>> GetAllPublishersAsync();
        Task<PublisherResponseDto> GetPublisherByIdAsync(int publisherId);
        Task<PublisherResponseDto> UpdatePublisherAsync(int publisherId, UpdatePublisherDto updatePublisherDto);
        Task<bool> DeletePublisherAsync(int publisherId);
    }
}