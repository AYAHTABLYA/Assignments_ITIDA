using System.ComponentModel.DataAnnotations;

namespace Project.DTOs
{
    public class MovieV1ResponseDTO
    {
        public int Id { get; set; }

        [Required]
        public string ?  Name { get; set; } 

       public bool AvailableInCinema { get; set; } = true;
  


    }
}
