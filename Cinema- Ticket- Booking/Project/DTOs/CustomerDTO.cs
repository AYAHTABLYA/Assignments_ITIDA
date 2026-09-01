using System.ComponentModel.DataAnnotations;

namespace Project.DTOs
{
    public class CustomerDTO
    {
       
            [Required]
            [StringLength(100)]
            public string Name { get; set; } = string.Empty;

            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;
        
        public int Id { get; set; }

    }
}
