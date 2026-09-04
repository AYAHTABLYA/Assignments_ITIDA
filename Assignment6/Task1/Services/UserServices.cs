using Task1.DTOs.Auth;
using Task1.Models;
using Task1.Repositories;

namespace Task1.Services
{
    public class UserServices : IUserService
    {
        private readonly IUser _userRepo;

        public UserServices(IUser userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<User> CreateUser(User user)
        {
            return await _userRepo.CreateUser(user);
        }

        public async Task<List<User>> GetAll()
        {
            return await _userRepo.GetAll();
        }

        public async Task<User?> Login(LoginRequestDTO request)
        {
            return await _userRepo.Login(request);
        }
    }
}