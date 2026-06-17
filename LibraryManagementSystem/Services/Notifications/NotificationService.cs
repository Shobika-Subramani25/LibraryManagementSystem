using AutoMapper;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs.Notifications;
using LibraryManagementSystem.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services.Notifications
{
    public class NotificationService : INotificationService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public NotificationService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<NotificationResponseDto>> GetNotificationsByUserIdAsync(int userId)
        {
            var userExists = await _context.Users.AnyAsync(u => u.UserId == userId);

            if (!userExists)
            {
                throw new AppException("User not found.", 404);
            }

            var notifications = await _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.NotificationDate)
                .ToListAsync();

            return _mapper.Map<List<NotificationResponseDto>>(notifications);
        }

        public async Task<bool> MarkAsReadAsync(int notificationId)
        {
            var notification = await _context.Notifications.FindAsync(notificationId);

            if (notification == null)
            {
                throw new AppException("Notification not found.", 404);
            }

            notification.Status = "Read";

            await _context.SaveChangesAsync();

            return true;
        }
    }
}