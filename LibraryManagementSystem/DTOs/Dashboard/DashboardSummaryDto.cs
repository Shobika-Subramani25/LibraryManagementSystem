namespace LibraryManagementSystem.DTOs.Dashboard
{
    public class DashboardSummaryDto
    {
        public int TotalUsers { get; set; }

        public int TotalBooks { get; set; }

        public int TotalAvailableBooks { get; set; }

        public int BorrowedBooks { get; set; }

        public int OverdueBooks { get; set; }

        public int LostBooks { get; set; }

        public int TotalReservations { get; set; }

        public int PendingFines { get; set; }
    }
}