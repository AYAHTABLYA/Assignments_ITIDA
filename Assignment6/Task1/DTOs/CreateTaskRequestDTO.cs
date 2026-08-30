namespace Task1.DTOs
{
    public class CreateTaskRequestDTO
    {
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
    }
}