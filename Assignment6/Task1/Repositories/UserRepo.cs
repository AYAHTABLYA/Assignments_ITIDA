using Task1.Data;
using Task1.Models;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions;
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
    }
}
