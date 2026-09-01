using System.ComponentModel.DataAnnotations;

namespace Project.DTOs
{
    public class MovieRequestDTO
    {
        [Required]
        [MaxLength(100)]
        public string ? Name { get; set; }
        [Required]
        [MaxLength(50)]
        public string ? Genre { get; set; } 
        [Required]
        public DateTime ReleaseDate { get; set; } 
        public bool AvailableInCinema { get; set; }

    }
}
