namespace LibraryManagementSystem.DTOs.Reservation
{
    public class ReservationResponseDto
    {
        public int ReservationId { get; set; }

        public int UserId { get; set; }

        public int BookId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string BookTitle { get; set; } = string.Empty;

        public DateTime ReservationDate { get; set; }

        public string ReservationStatus { get; set; } = string.Empty;
    }
}