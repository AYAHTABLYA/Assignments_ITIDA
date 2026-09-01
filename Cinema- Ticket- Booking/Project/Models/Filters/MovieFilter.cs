using Project.Models.NewFolder;

namespace Project.Models.Filters
{
    public class MovieFilter : PaginationParam
    {
        public string? Name { get; set; }
        public string? Sortby { get; set; }
        public string? Gerne { get; set; }
        public string? SortOrder { get; set; }



    }
}
