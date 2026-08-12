namespace Task1.Middleware
{
    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message)
        {
        }
    
    }
}
