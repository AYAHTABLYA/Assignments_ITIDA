using Task1.Models;

namespace Task1.Repositories
{
    public interface ITaskRepository
    {
        IQueryable<TaskApi> GetAllQueryable();
        Task<TaskApi?> GetByIdAsync(int id);
        Task AddAsync(TaskApi task);
        void Update(TaskApi task);
        void Delete(TaskApi task);
        Task SaveChangesAsync();
    }
}