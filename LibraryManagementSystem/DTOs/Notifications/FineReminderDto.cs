namespace LibraryManagementSystem.DTOs.Notifications
{
    public class FineReminderDto
    {
        public int FinePaymentId { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}