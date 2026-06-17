using Asp.Versioning;
using LibraryManagementSystem.DTOs.Users;
using LibraryManagementSystem.Services.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [ApiVersion("1.0")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllUsers()
        {
            return Ok(await _userService.GetAllUsersAsync());
        }

        [HttpGet("{userId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUserById(int userId)
        {
            return Ok(await _userService.GetUserByIdAsync(userId));
        }

        [HttpPut("{userId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateUser(int userId, UpdateUserDto updateUserDto)
        {
            return Ok(await _userService.UpdateUserAsync(userId, updateUserDto));
        }

        [HttpDelete("{userId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            return Ok(await _userService.DeleteUserAsync(userId));
        }

        [HttpPut("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto changePasswordDto)
        {
            var loggedInUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var role = User.FindFirst(ClaimTypes.Role)!.Value;

            if (role != "Admin" && loggedInUserId != changePasswordDto.UserId)
            {
                return Forbid();
            }

            var result = await _userService.ChangePasswordAsync(changePasswordDto);

            return Ok(new
            {
                message = "Password changed successfully",
                success = result
            });
        }

        [HttpGet("profile/{userId}")]
        [Authorize]
        public async Task<IActionResult> GetProfile(int userId)
        {
            var loggedInUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var role = User.FindFirst(ClaimTypes.Role)!.Value;

            if (role != "Admin" && loggedInUserId != userId)
            {
                return Forbid();
            }

            return Ok(await _userService.GetProfileAsync(userId));
        }

        [HttpPost("profile/{userId}/upload-picture")]
        [Authorize]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadProfilePicture(int userId, IFormFile profilePicture)
        {
            var loggedInUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var role = User.FindFirst(ClaimTypes.Role)!.Value;

            if (role != "Admin" && loggedInUserId != userId)
            {
                return Forbid();
            }

            return Ok(await _userService.UploadProfilePictureAsync(userId, profilePicture));
        }


        [HttpPut("profile/{userId}")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile(int userId, UpdateProfileDto updateProfileDto)
        {
            var loggedInUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            var role = User.FindFirst(ClaimTypes.Role)!.Value;

            if (role != "Admin" && loggedInUserId != userId)
            {
                return Forbid();
            }

            return Ok(await _userService.UpdateProfileAsync(userId, updateProfileDto));
        }

        [HttpPut("{userId}/role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ChangeUserRole(
    int userId,
    ChangeRoleDto changeRoleDto)
        {
            return Ok(
                await _userService.ChangeUserRoleAsync(
                    userId,
                    changeRoleDto));
        }
    }
}