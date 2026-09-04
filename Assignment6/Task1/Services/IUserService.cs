using Task1.DTOs.Auth;
using Task1.Models;

namespace Task1.Services
{
    public interface IUserService
    {
        Task<User> CreateUser(User user);
        Task<List<User>> GetAll();

       
        Task<User?> Login(LoginRequestDTO request);
    }
}