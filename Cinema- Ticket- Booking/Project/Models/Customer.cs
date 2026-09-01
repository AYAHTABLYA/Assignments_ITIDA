namespace Project.Models
{
    public class Customer : BaseEntity
    {

        public string ? Name { get; set; } = null;

        public string? Email { get; set; } = null; 

        /*Navigational properties */

        public required  ICollection<Booking> Bookings { get; set; }


    }
}
