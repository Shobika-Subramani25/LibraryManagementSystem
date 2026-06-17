namespace LibraryManagementSystem.DTOs.Notifications
{
    public class NotificationResponseDto
    {
        public int NotificationId { get; set; }

        public int UserId { get; set; }

        public string NotificationType { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public DateTime NotificationDate { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}