using Task1.Models;

namespace Task1.Repositories
{
    public interface IUser
    {
        public Task<User> CreateUser(User user);
        public Task <List<User>> GetAll();

        Task<User?> GetByEmail(string email);





    }
}
