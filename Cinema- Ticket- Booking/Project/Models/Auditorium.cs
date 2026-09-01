namespace Project.Models
{
    public class Auditorium : BaseEntity
    {
        public int RoomNumber { get; set; } = 0;

        public int Capacity { get; set; } = 0;

         public  bool Available { get; set; } = true;


        /* Navigational properties */

        public required  ICollection<ShowTime> Show { get; set; }



    }
}
