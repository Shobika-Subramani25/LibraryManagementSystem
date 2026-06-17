using AutoMapper;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs.Borrow;
using LibraryManagementSystem.DTOs.Notifications;
using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services.Email;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services.Borrow
{
    public class BorrowService : IBorrowService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;

        public BorrowService(
            AppDbContext context,
            IMapper mapper,
            IEmailService emailService)
        {
            _context = context;
            _mapper = mapper;
            _emailService = emailService;
        }

        public async Task<BorrowResponseDto> BorrowBookAsync(BorrowBookDto borrowBookDto)
        {
            var userExists = await _context.Users.AnyAsync(u => u.UserId == borrowBookDto.UserId);

            if (!userExists)
            {
                throw new AppException("User not found.", 400);
            }

            var book = await _context.Books.FindAsync(borrowBookDto.BookId);

            if (book == null)
            {
                throw new AppException("Book not found.", 400);
            }

            if (book.AvailableCopies <= 0)
            {
                throw new AppException("Book is not available for borrowing.", 400);
            }

            var activeBorrowCount = await _context.BorrowTransactions
                .CountAsync(b => b.UserId == borrowBookDto.UserId && b.BookStatus == "Borrowed");

            if (activeBorrowCount >= 5)
            {
                throw new AppException("User cannot borrow more than five books.", 400);
            }

            var borrowTransaction = new BorrowTransaction
            {
                UserId = borrowBookDto.UserId,
                BookId = borrowBookDto.BookId,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(10),
                BookStatus = "Borrowed",
                FineAmount = 0
            };

            book.AvailableCopies--;

            _context.BorrowTransactions.Add(borrowTransaction);
            await _context.SaveChangesAsync();

            return await GetBorrowTransactionByIdAsync(borrowTransaction.BorrowId);
        }

        public async Task<BorrowResponseDto> ReturnBookAsync(int borrowId)
        {
            var borrowTransaction = await _context.BorrowTransactions
                .Include(b => b.Book)
                .FirstOrDefaultAsync(b => b.BorrowId == borrowId);

            if (borrowTransaction == null)
            {
                throw new AppException("Borrow transaction not found.", 400);
            }

            if (borrowTransaction.BookStatus == "Returned")
            {
                throw new AppException("Book is already returned.", 400);
            }

            borrowTransaction.ReturnDate = DateTime.Now;

            if (borrowTransaction.ReturnDate > borrowTransaction.DueDate)
            {
                var lateDays = (borrowTransaction.ReturnDate.Value.Date - borrowTransaction.DueDate.Date).Days;
                borrowTransaction.FineAmount = lateDays * 5;
                borrowTransaction.BookStatus = "Overdue";
            }
            else
            {
                borrowTransaction.FineAmount = 0;
                borrowTransaction.BookStatus = "Returned";
            }

            if (borrowTransaction.Book != null)
            {
                borrowTransaction.Book.AvailableCopies++;
            }

            if (borrowTransaction.FineAmount > 0)
            {
                var finePayment = new FinePayment
                {
                    BorrowId = borrowTransaction.BorrowId,
                    UserId = borrowTransaction.UserId,
                    FineAmount = borrowTransaction.FineAmount,
                    FineStatus = "Pending"
                };

                _context.FinePayments.Add(finePayment);
            }

            await _context.SaveChangesAsync();

            return await GetBorrowTransactionByIdAsync(borrowId);
        }

        public async Task<List<BorrowResponseDto>> GetAllBorrowTransactionsAsync()
        {
            var borrowTransactions = await _context.BorrowTransactions
                .Include(b => b.User)
                .Include(b => b.Book)
                .ToListAsync();

            return _mapper.Map<List<BorrowResponseDto>>(borrowTransactions);
        }

        public async Task<BorrowResponseDto> GetBorrowTransactionByIdAsync(int borrowId)
        {
            var borrowTransaction = await _context.BorrowTransactions
                .Include(b => b.User)
                .Include(b => b.Book)
                .FirstOrDefaultAsync(b => b.BorrowId == borrowId);

            if (borrowTransaction == null)
            {
                throw new AppException("Borrow transaction not found.", 400);
            }

            return _mapper.Map<BorrowResponseDto>(borrowTransaction);
        }

        public async Task<List<BorrowResponseDto>> GetBorrowTransactionsByUserIdAsync(int userId)
        {
            var userExists = await _context.Users.AnyAsync(u => u.UserId == userId);

            if (!userExists)
            {
                throw new AppException("User not found.", 404);
            }

            var borrowTransactions = await _context.BorrowTransactions
                .Include(b => b.User)
                .Include(b => b.Book)
                .Where(b => b.UserId == userId)
                .ToListAsync();

            return _mapper.Map<List<BorrowResponseDto>>(borrowTransactions);
        }

        public async Task<BorrowResponseDto> MarkBookAsLostAsync(int borrowId)
        {
            var borrowTransaction = await _context.BorrowTransactions
                .Include(b => b.Book)
                .FirstOrDefaultAsync(b => b.BorrowId == borrowId);

            if (borrowTransaction == null)
            {
                throw new AppException("Borrow transaction not found.", 404);
            }

            if (borrowTransaction.BookStatus == "Returned")
            {
                throw new AppException("Returned book cannot be marked as lost.", 400);
            }

            if (borrowTransaction.BookStatus == "Lost")
            {
                throw new AppException("Book is already marked as lost.", 400);
            }

            borrowTransaction.ReturnDate = DateTime.Now;
            borrowTransaction.BookStatus = "Lost";

            if (borrowTransaction.Book != null)
            {
                borrowTransaction.FineAmount = borrowTransaction.Book.CostOfBook;
            }

            await _context.SaveChangesAsync();

            return await GetBorrowTransactionByIdAsync(borrowId);
        }

        public async Task<bool> SendReturnRequestAsync(ReturnRequestDto returnRequestDto)
        {
            var borrowTransaction = await _context.BorrowTransactions
                .Include(b => b.User)
                .Include(b => b.Book)
                .FirstOrDefaultAsync(b => b.BorrowId == returnRequestDto.BorrowId);

            if (borrowTransaction == null)
            {
                throw new AppException("Borrow transaction not found.", 404);
            }

            if (borrowTransaction.BookStatus == "Returned")
            {
                throw new AppException("Book is already returned.", 400);
            }

            if (borrowTransaction.BookStatus == "Lost")
            {
                throw new AppException("Book is already marked as lost.", 400);
            }

            var message = string.IsNullOrWhiteSpace(returnRequestDto.Message)
                ? $"Please return the book '{borrowTransaction.Book?.Title}' as soon as possible."
                : returnRequestDto.Message;

            var notification = new Notification
            {
                UserId = borrowTransaction.UserId,
                NotificationType = "Return Request",
                Message = message,
                NotificationDate = DateTime.Now,
                Status = "Unread"
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            if (borrowTransaction.User != null)
            {
                await _emailService.SendEmailAsync(
                    borrowTransaction.User.Email,
                    "Library Return Request",
                    message);
            }

            return true;
        }
    }
}