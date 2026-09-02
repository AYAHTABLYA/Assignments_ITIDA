using Task1.Models;

namespace Task1.Services
{
    public interface IJwtService
    {
        public string GenerateToken(User user);
    }
}
