using System.ComponentModel.DataAnnotations;

namespace Project.DTOs
{
    public class BookingDTO
    {

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int ShowTimeId { get; set; }

        public int Id { get; set; }


        public DateTime? BookingDate { get; set; }
        public string? Status { get; set; }


        public string? CustomerName { get; set; }
        public string? MovieName { get; set; }
        public int? AuditoriumRoomNumber { get; set; }
        public DateTime? ShowTimeDate { get; set; }

    }
}
