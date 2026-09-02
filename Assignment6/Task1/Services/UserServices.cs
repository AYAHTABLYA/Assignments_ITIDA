using Task1.Models;
using Task1.Repositories;

namespace Task1.Services
{
    public class UserServices : IUserService

    {
        private readonly IUser _UserRepo;
        public UserServices(IUser userRepo)
        {
            _UserRepo = userRepo;
        }
        public async Task<User> CreateUser(User user)
        {
          return await _UserRepo.CreateUser(user);
        }

        public async Task<List<User>> GetAll()
        {
            return await _UserRepo.GetAll();
        }


        public async Task<User?> GetByEmail(string email)
        {
            return await _UserRepo.GetByEmail(email);
        }

    }
}
