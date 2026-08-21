using Task1.Data;
using Task1.Models;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions;

namespace Task1.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly ApplicationDbContext _context;
        public TaskRepository(ApplicationDbContext context) => _context = context;
        public async Task<TaskApi?> GetByIdAsync(int id) =>
       await _context.TasksApi.FindAsync(id);

        public async Task AddAsync(TaskApi task) => await _context.TasksApi.AddAsync(task);

        public Task UpdateAsync(TaskApi task)
        {
            _context.TasksApi.Update(task);
            return Task.CompletedTask;
        }
        public async Task<Task> DeleteAsync(TaskApi task)
        {

            _context.TasksApi.Remove(task);
            return Task.CompletedTask;



        }
       public Task SaveChangesAsync() => _context.SaveChangesAsync();


        public async Task<TaskApi?> Login(TaskApi task)
        {
         var query = await _context.TasksApi.AsQueryable();
           if 
        }

    } }