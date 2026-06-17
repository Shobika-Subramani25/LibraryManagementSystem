using AutoMapper;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs.Users;
using LibraryManagementSystem.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;

namespace LibraryManagementSystem.Services.Users
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public UserService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<UserResponseDto>> GetAllUsersAsync()
        {
            var users = await _context.Users
                .Include(u => u.Role)
                .ToListAsync();

            return _mapper.Map<List<UserResponseDto>>(users);
        }

        public async Task<UserResponseDto> GetUserByIdAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
            {
                throw new AppException("User not found.", 404);
            }

            return _mapper.Map<UserResponseDto>(user);
        }

        public async Task<UserResponseDto> UpdateUserAsync(int userId, UpdateUserDto updateUserDto)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
            {
                throw new AppException("User not found.", 404);
            }

            _mapper.Map(updateUserDto, user);

            await _context.SaveChangesAsync();

            return _mapper.Map<UserResponseDto>(user);
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user == null)
            {
                throw new AppException("User not found.", 404);
            }

            var hasActiveBorrow = await _context.BorrowTransactions
                .AnyAsync(b =>
                    b.UserId == userId &&
                    (b.BookStatus == "Borrowed" ||
                     b.BookStatus == "Overdue" ||
                     b.BookStatus == "Lost"));

            if (hasActiveBorrow)
            {
                throw new AppException(
                    "User cannot be deleted because the user has active, overdue, or lost book records.",
                    400);
            }

            var hasPendingFine = await _context.FinePayments
                .AnyAsync(f =>
                    f.UserId == userId &&
                    f.FineStatus == "Pending");

            if (hasPendingFine)
            {
                throw new AppException(
                    "User cannot be deleted because the user has pending fine payments.",
                    400);
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ChangePasswordAsync(ChangePasswordDto changePasswordDto)
        {
            var user = await _context.Users.FindAsync(changePasswordDto.UserId);

            if (user == null)
            {
                throw new AppException("User not found.", 404);
            }

            bool isCurrentPasswordValid = BCrypt.Net.BCrypt.Verify(
                changePasswordDto.CurrentPassword,
                user.PasswordHash);

            if (!isCurrentPasswordValid)
            {
                throw new AppException("Current password is incorrect.", 400);
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(changePasswordDto.NewPassword);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<UserResponseDto> GetProfileAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
            {
                throw new AppException("User not found.", 404);
            }

            return _mapper.Map<UserResponseDto>(user);
        }

        public async Task<UserResponseDto> UploadProfilePictureAsync(int userId, IFormFile file)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
            {
                throw new AppException("User not found.", 404);
            }

            if (file == null || file.Length == 0)
            {
                throw new AppException("Please upload a valid image.", 400);
            }

            var uploadsFolder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "uploads",
                "profiles");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            user.ProfilePicture = $"/uploads/profiles/{fileName}";

            await _context.SaveChangesAsync();

            return _mapper.Map<UserResponseDto>(user);
        }

        public async Task<UserResponseDto> UpdateProfileAsync(int userId, UpdateProfileDto updateProfileDto)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
            {
                throw new AppException("User not found.", 404);
            }

            user.Name = updateProfileDto.Name;
            user.ContactNumber = updateProfileDto.ContactNumber;
            user.Address = updateProfileDto.Address;
            user.ProfilePicture = updateProfileDto.ProfilePicture;

            await _context.SaveChangesAsync();

            return _mapper.Map<UserResponseDto>(user);
        }

        public async Task<UserResponseDto> ChangeUserRoleAsync(int userId, ChangeRoleDto changeRoleDto)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
            {
                throw new AppException("User not found.", 404);
            }

            var roleExists = await _context.Roles
                .AnyAsync(r => r.RoleId == changeRoleDto.RoleId);

            if (!roleExists)
            {
                throw new AppException("Role not found.", 404);
            }

            user.RoleId = changeRoleDto.RoleId;

            await _context.SaveChangesAsync();

            return await GetUserByIdAsync(userId);
        }
    }
}