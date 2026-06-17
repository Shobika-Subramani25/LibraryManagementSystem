using Asp.Versioning;
using LibraryManagementSystem.DTOs.Publishers;
using LibraryManagementSystem.Services.Publishers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    public class PublishersController : ControllerBase
    {
        private readonly IPublisherService _publisherService;

        public PublishersController(IPublisherService publisherService)
        {
            _publisherService = publisherService;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddPublisher(CreatePublisherDto createPublisherDto)
        {
            return Ok(await _publisherService.AddPublisherAsync(createPublisherDto));
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllPublishers()
        {
            return Ok(await _publisherService.GetAllPublishersAsync());
        }

        [HttpGet("{publisherId}")]
        [Authorize]
        public async Task<IActionResult> GetPublisherById(int publisherId)
        {
            return Ok(await _publisherService.GetPublisherByIdAsync(publisherId));
        }

        [HttpPut("{publisherId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdatePublisher(int publisherId, UpdatePublisherDto updatePublisherDto)
        {
            return Ok(await _publisherService.UpdatePublisherAsync(publisherId, updatePublisherDto));
        }

        [HttpDelete("{publisherId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeletePublisher(int publisherId)
        {
            return Ok(await _publisherService.DeletePublisherAsync(publisherId));
        }
    }
}