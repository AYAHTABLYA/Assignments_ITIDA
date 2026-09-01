namespace Project.Models
{
    public class Movie : BaseEntity
    {
      
        public string? Name { get; set; }

        public bool AvailableInCinema { get; set; } = true;

        public DateTime ReleaseDate { get; set; } = DateTime.Now;

        public string Genre { get; set; } = "Action";

        public required ICollection<ShowTime> Shows { get; set; }

    }
}
