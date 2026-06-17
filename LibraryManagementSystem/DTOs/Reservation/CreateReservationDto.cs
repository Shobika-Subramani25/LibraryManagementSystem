using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.DTOs.Reservation
{
    public class CreateReservationDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public int BookId { get; set; }
    }
}