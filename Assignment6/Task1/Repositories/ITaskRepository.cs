
using Task1.Models;

namespace Task1.Repositories
{
    public interface ITaskRepository
    {
        Task<TaskApi> CreateAsync(TaskApi task);
        IQueryable<TaskApi> GetAllQueryable();

        public interface ITaskRepository
        {
            IQueryable<TaskApi> GetAllQueryable();
            Task<TaskApi?> GetByIdAsync(int id);
            Task AddAsync(TaskApi task);
            Task UpdateAsync(TaskApi task);
            Task DeleteAsync(TaskApi task);
            Task SaveChangesAsync();
        }
    }
}
