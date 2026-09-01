namespace Project.Exceptions
{
    public class MovieHasActiveShowTimesException : Exception

    {
        public MovieHasActiveShowTimesException() : base("Cannot delete movie because it has associated show times.") {
        }

    }
}
