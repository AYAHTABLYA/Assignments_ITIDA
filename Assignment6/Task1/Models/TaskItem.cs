namespace Task1.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string ? Description { get; set; }
        public int UserId { get; set; }

        // Navigation Property
        public User? User { get; set; }
    }
}
