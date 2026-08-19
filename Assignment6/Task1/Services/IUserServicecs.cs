using Task1.Models;

namespace Task1.Services
{
    public interface IUserServicecs
    {
        public Task<User> CreateUser(User user);
        public Task <List<User>>GetAll();
    }
}
