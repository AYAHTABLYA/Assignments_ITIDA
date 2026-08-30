namespace Task1.DTOs
{
    public class UpdateTaskRequestDTO
    {
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
    }
}