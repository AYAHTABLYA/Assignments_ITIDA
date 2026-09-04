
using Microsoft.EntityFrameworkCore;
using Task1.Data;
using Task1.Models;
using Task1.Repositories;

namespace DotNet_Template_31.Repistories
{
    public class TaskItemRepo : ITaskItemRepo
    {
        private ApplicationDbContext _dbContext;

        public TaskItemRepo(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<TaskItem> CreateTask(TaskItem task)
        {
            _dbContext.TaskItems.Add(task);
            await _dbContext.SaveChangesAsync();

            return task;
        }

        public async Task<IEnumerable<TaskItem>> GetAll()
        {
            return await _dbContext.TaskItems.ToListAsync();
        }

        public async Task<TaskItem> GetTaskById(int id)
        {
            var task = await _dbContext.TaskItems.FindAsync(id);

            return task;
        }
    }
}
