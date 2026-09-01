using System.ComponentModel.DataAnnotations;

namespace Project.DTOs
{
    
    
        public class AuditoriumDTO
        {
            [Required]
            public int RoomNumber { get; set; }

            [Required]
            [Range(1, int.MaxValue, ErrorMessage = "Capacity must be greater than 0.")]
            public int Capacity { get; set; }

            public bool Available { get; set; } = true;

            public int Id { get; set; }
        }


    
}
