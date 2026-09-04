using Task1.Data;
using Task1.Models;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions;
using Task1.DTOs.Auth;
namespace Task1.Repositories
{
    public class UserRepo : IUser
    {

        private readonly ApplicationDbContext _dbcontext;

        public UserRepo(ApplicationDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        } 

        public async Task<User> CreateUser(User user)
        {
            _dbcontext.Users.Add(user);
            await _dbcontext.SaveChangesAsync();
            return user;

        }

        public async Task<List<User>> GetAll()
        {
           return await _dbcontext.Users.ToListAsync<User>();

        }

        public async Task<User?> Login(LoginRequestDTO request)
        {
            var userFound = await _dbcontext.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (userFound == null)
                return null;

            if (!BCrypt.Net.BCrypt.Verify(
                request.Password,
                userFound.Password))
                return null;

            return userFound;
        }

    }
}
