namespace Project.Models
{
    public class ShowTime : BaseEntity
    {

     
        public DateTime Time { get; set; } = DateTime.Now;

        public int  MovieID { get; set; } // Foreign key to Movie
        public int AuidtoriumID { get; set; } // Foreign key to Auditorium
   

        /* Navigational properties */
        public required   Movie  Movie  { get; set; }
        public required   ICollection<Booking> Bookings { get; set; }
        
        public required   Auditorium Auditorium { get; set; }

       

    }
}
