using AutoMapper;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.DTOs.Reservation;
using LibraryManagementSystem.Exceptions;
using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services.Reservations
{
    public class ReservationService : IReservationService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ReservationService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ReservationResponseDto> CreateReservationAsync(CreateReservationDto createReservationDto)
        {
            var userExists = await _context.Users.AnyAsync(u => u.UserId == createReservationDto.UserId);

            if (!userExists)
            {
                throw new AppException("User not found.", 400);
            }

            var book = await _context.Books.FindAsync(createReservationDto.BookId);

            if (book == null)
            {
                throw new AppException("Book not found.", 400);
            }

            if (book.AvailableCopies > 0)
            {
                throw new AppException("Book is available. Reservation is allowed only when book is on loan.", 400);
            }

            var activeBorrowCount = await _context.BorrowTransactions
                .CountAsync(b => b.UserId == createReservationDto.UserId && b.BookStatus == "Borrowed");

            if (activeBorrowCount >= 5)
            {
                throw new AppException("User cannot reserve because borrowing limit of five books is reached.", 400);
            }

            var reservation = new Reservation
            {
                UserId = createReservationDto.UserId,
                BookId = createReservationDto.BookId,
                ReservationDate = DateTime.Now,
                ReservationStatus = "Pending"
            };

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            return await GetReservationByIdAsync(reservation.ReservationId);
        }

        public async Task<List<ReservationResponseDto>> GetAllReservationsAsync()
        {
            var reservations = await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Book)
                .ToListAsync();

            return _mapper.Map<List<ReservationResponseDto>>(reservations);
        }

        public async Task<ReservationResponseDto> GetReservationByIdAsync(int reservationId)
        {
            var reservation = await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Book)
                .FirstOrDefaultAsync(r => r.ReservationId == reservationId);

            if (reservation == null)
            {
                throw new AppException("Reservation not found.", 400);
            }

            return _mapper.Map<ReservationResponseDto>(reservation);
        }

        public async Task<bool> CancelReservationAsync(int reservationId)
        {
            var reservation = await _context.Reservations.FindAsync(reservationId);

            if (reservation == null)
            {
                throw new AppException("Reservation not found.", 400);
            }

            reservation.ReservationStatus = "Cancelled";
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<ReservationResponseDto>> GetReservationsByUserIdAsync(int userId)
        {
            var userExists = await _context.Users.AnyAsync(u => u.UserId == userId);

            if (!userExists)
            {
                throw new AppException("User not found.", 404);
            }

            var reservations = await _context.Reservations
                .Include(r => r.User)
                .Include(r => r.Book)
                .Where(r => r.UserId == userId)
                .ToListAsync();

            return _mapper.Map<List<ReservationResponseDto>>(reservations);
        }

    }
}