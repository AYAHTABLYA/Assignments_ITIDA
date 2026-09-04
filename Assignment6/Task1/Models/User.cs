using System.ComponentModel.DataAnnotations;
using Task1.Enums;

namespace Task1.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        public  string Name { get; set; }



        public List<TaskApi> TasksItems { get; set; } = new();


        public ICollection<TaskItem> TaskItems = new List<TaskItem>();

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public  string Email { get; set; }
        [Required]
        [MaxLength (255)]
        public string Password { get; set; }

        public Role Role { get; set; } = Role.User;

        public Departments Department { get; set; } = Departments.HR;

    }
}
