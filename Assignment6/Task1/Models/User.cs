namespace Task1.Models
{
    public class User
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public List<TaskItem> Tasks { get; set; } = new List<TaskItem>();

    }
}
