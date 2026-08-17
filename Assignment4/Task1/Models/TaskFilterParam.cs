namespace Task1.Models
{
    public class TaskFilterParam : PaginationParam 
    {
        public string? Search { get; set; }
        public bool? IsCompleted { get; set; }
        public string? SortBy { get; set; }
        public DateTime? CreatedAfter { get; set; }
        public DateTime? CreatedBefore { get; set; }


    }
}
