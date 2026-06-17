using LibraryManagementSystem.DTOs.Users;
using Microsoft.AspNetCore.Http;

namespace LibraryManagementSystem.Services.Users
{
    public interface IUserService
    {
        Task<List<UserResponseDto>> GetAllUsersAsync();

        Task<UserResponseDto> GetUserByIdAsync(int userId);

        Task<UserResponseDto> UpdateUserAsync(int userId, UpdateUserDto updateUserDto);

        Task<bool> DeleteUserAsync(int userId);

        Task<bool> ChangePasswordAsync(ChangePasswordDto changePasswordDto);

        Task<UserResponseDto> GetProfileAsync(int userId);

        Task<UserResponseDto> UploadProfilePictureAsync(int userId, IFormFile file);

        Task<UserResponseDto> UpdateProfileAsync(
            int userId,
            UpdateProfileDto updateProfileDto);

        Task<UserResponseDto> ChangeUserRoleAsync(int userId, ChangeRoleDto changeRoleDto);
    }
}