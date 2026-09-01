
using Microsoft.EntityFrameworkCore;
using Project.Data;

namespace Project.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _dbContext;
        protected readonly DbSet<T> _dbSet;

        public Repository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = dbContext.Set<T>();
        }


        public async Task<T> AddAsync(T entity)
        {
             _dbContext.Add(entity);
            await _dbContext.SaveChangesAsync();
            return entity;

        }

        public async Task<bool> DeleteAsync(int id)
        {

            var Exist = await _dbSet.FindAsync(id);
            if (Exist == null) return false;
            _dbSet.Remove(Exist);
            await _dbContext.SaveChangesAsync();
            return true;
            
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<T> UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }
        public IQueryable<T> Query()
        {
            return _dbSet.AsQueryable();
        }
    }
}
