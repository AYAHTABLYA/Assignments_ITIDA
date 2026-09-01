namespace Project.Exceptions
{
    public class BookingNotFoundException : Exception
    {
        public BookingNotFoundException():base("Booking not found.")
        {

        }
    }
}
