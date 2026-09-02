using Task1.Models;

namespace Task1.Services
{
    public interface IUserService
    {
        public Task<User> CreateUser(User user);
        public Task <List<User>>GetAll();


        Task<User?> GetByEmail(string email);
    }
}
