namespace LibraryManagementSystem.DTOs.Users
{
    public class UpdateProfileDto
    {
        public string Name { get; set; } = string.Empty;

        public string ContactNumber { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string ProfilePicture { get; set; } = string.Empty;
    }
}