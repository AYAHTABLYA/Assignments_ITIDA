using Task1.Data;
using Task1.Models;
using Microsoft.EntityFrameworkCore;

namespace Task1.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ApplicationDbContext _context;

        public TaskRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<TaskApi> GetAllQueryable() => _context.Tasks.AsQueryable();

        public async Task<TaskApi?> GetByIdAsync(int id) =>
            await _context.Tasks.FindAsync(id);

        public async Task AddAsync(TaskApi task) =>
            await _context.Tasks.AddAsync(task);

        public void Update(TaskApi task) =>
            _context.Tasks.Update(task);

        public void Delete(TaskApi task) =>
            _context.Tasks.Remove(task);

        public Task SaveChangesAsync() => _context.SaveChangesAsync();
    }
}