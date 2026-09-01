using System.ComponentModel.DataAnnotations;

namespace Project.DTOs
{
    public class ShowTimeDTO
    {
        [Required]
        public DateTime Time { get; set; }

        [Required]
        public int MovieId { get; set; }

        [Required]
        public int AuditoriumId { get; set; }
        public int Id { get; set; }


        public string? MovieName { get; set; }
        public int? AuditoriumRoomNumber { get; set; }

    }
}
