namespace LibraryManagementSystem.DTOs.Users
{
    public class UserResponseDto
    {
        public int UserId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Gender { get; set; } = string.Empty;

        public string ContactNumber { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string RoleName { get; set; } = string.Empty;

        public string? ProfilePicture { get; set; }

    }
}