using Project.Models.NewFolder;

namespace Project.Models.Filters
{
    public class BookingFilter : PaginationParam
    {
        public int CustomerId { get; set; }
        public int ShowTimeId { get; set; }

        public string ? CustomerName { get; set; }

        public string ?  Status { get; set; }

    }
}
