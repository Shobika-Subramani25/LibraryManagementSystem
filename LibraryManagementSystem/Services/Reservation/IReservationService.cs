using LibraryManagementSystem.DTOs.Reservation;

namespace LibraryManagementSystem.Services.Reservations
{
    public interface IReservationService
    {
        Task<ReservationResponseDto> CreateReservationAsync(CreateReservationDto createReservationDto);

        Task<List<ReservationResponseDto>> GetAllReservationsAsync();

        Task<ReservationResponseDto> GetReservationByIdAsync(int reservationId);

        Task<bool> CancelReservationAsync(int reservationId);

        Task<List<ReservationResponseDto>> GetReservationsByUserIdAsync(int userId);


    }
}