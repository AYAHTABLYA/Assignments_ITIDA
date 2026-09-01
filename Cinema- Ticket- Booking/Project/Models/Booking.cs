
using Project.Enums;

namespace Project.Models
{
    public class Booking : BaseEntity
    {

        public DateTime BookingDate { get; set; } = DateTime.Now;

        public BookingStatus Status { get; set; } = BookingStatus.Pending; // e.g., Pending, Confirmed, Cancelled


        /*Foreign keys */

        public int CustomerId { get; set; } 

        public int ShowTimeId { get; set; }

        /* Navigational properties */

        public  required  Customer Customer { get; set; } 
        public required  ShowTime ShowTime { get; set; }


    }
}
