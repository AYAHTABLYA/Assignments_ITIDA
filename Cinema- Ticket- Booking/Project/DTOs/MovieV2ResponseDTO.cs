using System.ComponentModel.DataAnnotations;

namespace Project.DTOs
{
    public class MovieV2ResponseDTO
    {
        public int Id { get; set; }
        [Required]
        public string? Name { get; set; }
        [Required]
        public string ? Genre { get; set; } 

        public DateTime ReleaseDate { get; set; } = DateTime.Now;

        public bool AvailableInCinema { get; set; } = true;


    }
}
