using Task1.DTOs.Auth;
using Task1.Models;

namespace Task1.Services
{
    public interface IUserService
    {
        public Task<User> CreateUser(User user);
        public Task <List<User>>GetAll();
        public Task<User> Login(LoginRequestDTO requestDTO);
       
        Task Login(string email);
    }
}
