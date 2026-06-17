using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs.Dashboard;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
        {
            return new DashboardSummaryDto
            {
                TotalUsers = await _context.Users.CountAsync(),

                TotalBooks = await _context.Books.CountAsync(),

                TotalAvailableBooks = await _context.Books
                    .SumAsync(b => b.AvailableCopies),

                BorrowedBooks = await _context.BorrowTransactions
                    .CountAsync(b => b.BookStatus == "Borrowed"),

                OverdueBooks = await _context.BorrowTransactions
                    .CountAsync(b => b.BookStatus == "Overdue"),

                LostBooks = await _context.BorrowTransactions
                    .CountAsync(b => b.BookStatus == "Lost"),

                TotalReservations = await _context.Reservations.CountAsync(),

                PendingFines = await _context.FinePayments
                    .CountAsync(f => f.FineStatus == "Pending")
            };
        }
    }
}