using LibraryManagementSystem.DTOs.Notifications;

namespace LibraryManagementSystem.Services.Notifications
{
    public interface INotificationService
    {
        Task<List<NotificationResponseDto>> GetNotificationsByUserIdAsync(int userId);

        Task<bool> MarkAsReadAsync(int notificationId);
    }
}